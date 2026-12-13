using System.Globalization;
using System.Security.Cryptography;
using FitCRModels;
using FitCRModels.Enums;

namespace FitCRController
{
    /// <summary>Controlador del registro y el perfil de los usuarios, y de la información de los entrenadores.</summary>
    public class UserController : BaseController
    {
        private const int MinimumAge = 12;
        private const int MaximumAge = 100;

        private readonly NotificationController notificationController;

        /// <summary>Crea el controlador.</summary>
        /// <param name="informationService">Servicio con los datos de la aplicación.</param>
        /// <param name="notificationController">Se usa para dar la notificación de bienvenida.</param>
        public UserController(InformationService informationService, NotificationController notificationController)
            : base(informationService)
        {
            this.notificationController = notificationController;
        }

        /// <summary>Registra un usuario básico nuevo. Se le asigna el primer entrenador del gimnasio. Si sale bien, el identificador nuevo viene en el resultado.</summary>
        /// <param name="name">Nombre.</param>
        /// <param name="lastName">Apellidos.</param>
        /// <param name="email">Correo electrónico.</param>
        /// <param name="number">Número de teléfono.</param>
        /// <param name="username">Nombre de usuario.</param>
        /// <param name="password">Contraseña.</param>
        /// <param name="birthDate">Fecha de nacimiento.</param>
        /// <param name="weight">Peso en kilogramos.</param>
        /// <param name="height">Estatura en metros.</param>
        /// <returns>El resultado de la operación con el identificador del usuario creado.</returns>
        public OperationResult Register(string name, string lastName, string email, string number, string username, string password, DateTime birthDate, double weight, double height)
        {
            var error = this.ValidateRegistration(name, lastName, email, number, username, password, birthDate) ?? ValidateBody(weight, height);
            if (error != null)
            {
                return OperationResult.Fail(error);
            }

            var id = IdGenerator.Next("U", this.InformationService.Users.Select(u => u.Id), 3);
            var trainer = this.InformationService.Trainers.FirstOrDefault(t => t.TrainerType == TrainerType.Gym);

            this.InformationService.Users.Add(new BasicUser(
                id,
                name.Trim(),
                lastName.Trim(),
                email.Trim(),
                number.Trim(),
                username.Trim(),
                password,
                CsvFormat.Code(Role.BasicUser),
                CsvFormat.Date(birthDate),
                CsvFormat.Number(weight),
                CsvFormat.Number(height),
                trainer?.Id ?? string.Empty));

            this.InformationService.Save(this.InformationService.Users);
            this.notificationController.Add(id, "Bienvenido a Fit.CR. Ya puedes empezar a registrar tus visitas.");
            return OperationResult.Ok("Usuario registrado.", id);
        }

        /// <summary>Actualiza el correo, el teléfono y, si se da una nueva, la contraseña del usuario que tiene la sesión iniciada.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <param name="email">Correo nuevo.</param>
        /// <param name="number">Teléfono nuevo.</param>
        /// <param name="currentPassword">Contraseña actual, necesaria solo si se cambia la contraseña.</param>
        /// <param name="newPassword">Contraseña nueva, vacía si no se cambia.</param>
        /// <returns>El resultado de la operación.</returns>
        public OperationResult UpdateProfile(string userId, string email, string number, string currentPassword, string newPassword)
        {
            var user = this.GetUser(userId);
            if (user == null || this.InformationService.CurrentPerson?.Id != userId)
            {
                return OperationResult.Fail("Solo puedes editar tu propio perfil.");
            }

            var error = this.ValidateProfile(user, email, number, currentPassword, newPassword);
            if (error != null)
            {
                return OperationResult.Fail(error);
            }

            user.Email = email.Trim();
            user.Number = new PhoneNumber(number.Trim());
            if (!string.IsNullOrEmpty(newPassword))
            {
                user.Password = newPassword;
            }

            this.InformationService.Save(this.InformationService.Users);
            return OperationResult.Ok("Perfil actualizado.");
        }

        /// <summary>Busca un usuario por su identificador.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <returns>El usuario, o null si no existe.</returns>
        public BasicUser? GetUser(string userId)
        {
            return this.InformationService.Users.FirstOrDefault(u => u.Id == userId);
        }

        /// <summary>Busca un entrenador por su identificador.</summary>
        /// <param name="trainerId">Identificador del entrenador.</param>
        /// <returns>El entrenador, o null si no existe.</returns>
        public Trainer? GetTrainer(string trainerId)
        {
            return this.InformationService.Trainers.FirstOrDefault(t => t.Id == trainerId);
        }

        /// <summary>Obtiene todos los usuarios del gimnasio, ordenados por nombre.</summary>
        /// <returns>La lista de usuarios.</returns>
        public List<BasicUser> GetAllUsers()
        {
            return this.InformationService.Users
                .OrderBy(u => u.Name)
                .ThenBy(u => u.LastName)
                .ToList();
        }

        /// <summary>Restablece la contraseña de un usuario con una temporal. Solo lo puede hacer un administrador.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <returns>El resultado de la operación. La contraseña temporal viene en el identificador del resultado.</returns>
        public OperationResult ResetPassword(string userId)
        {
            var notAllowed = this.EnsureAdmin();
            if (notAllowed != null)
            {
                return notAllowed;
            }

            var user = this.GetUser(userId);
            if (user == null)
            {
                return OperationResult.Fail("El usuario no existe.");
            }

            var temporary = "Fit" + RandomNumberGenerator.GetInt32(1000, 10000).ToString(CultureInfo.InvariantCulture);
            user.Password = temporary;
            this.InformationService.Save(this.InformationService.Users);
            this.notificationController.Add(userId, "Un administrador restableció tu contraseña. Cámbiala desde Mi perfil.");
            return OperationResult.Ok($"Contraseña temporal de {user.Name}: {temporary}", temporary);
        }

        /// <summary>Activa o desactiva la cuenta de un usuario. Una cuenta desactivada no puede iniciar sesión ni recibe cobros nuevos. Solo lo puede hacer un administrador.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <param name="isActive">True para activar la cuenta, false para desactivarla.</param>
        /// <returns>El resultado de la operación.</returns>
        public OperationResult SetActive(string userId, bool isActive)
        {
            var notAllowed = this.EnsureAdmin();
            if (notAllowed != null)
            {
                return notAllowed;
            }

            var user = this.GetUser(userId);
            if (user == null)
            {
                return OperationResult.Fail("El usuario no existe.");
            }

            user.IsActive = isActive;
            this.InformationService.Save(this.InformationService.Users);
            return OperationResult.Ok(isActive ? "Cuenta activada." : "Cuenta desactivada.");
        }

        /// <summary>Obtiene los usuarios que atiende un entrenador, ordenados por nombre.</summary>
        /// <param name="trainerId">Identificador del entrenador.</param>
        /// <returns>La lista de usuarios.</returns>
        public List<BasicUser> GetUsersOfTrainer(string trainerId)
        {
            return this.InformationService.Users
                .Where(u => u.TrainerId == trainerId)
                .OrderBy(u => u.Name)
                .ThenBy(u => u.LastName)
                .ToList();
        }

        private static string? ValidateBody(double weight, double height)
        {
            return Validation.WeightError(weight) ?? Validation.HeightError(height);
        }

        private static bool IsValidEmail(string email)
        {
            return email.Contains('@') && email.Contains('.');
        }

        private static bool IsValidNumber(string number)
        {
            try
            {
                _ = new PhoneNumber(number);
                return true;
            }
            catch (Exception ex) when (ex is FormatException || ex is OverflowException || ex is IndexOutOfRangeException)
            {
                return false;
            }
        }

        private static string? ValidateAge(DateTime birthDate)
        {
            var age = DateTime.Today.Year - birthDate.Year;
            if (birthDate.Date > DateTime.Today.AddYears(-age))
            {
                age--;
            }

            return age < MinimumAge || age > MaximumAge ? $"La edad debe estar entre {MinimumAge} y {MaximumAge} años." : null;
        }

        private string? ValidateRegistration(string name, string lastName, string email, string number, string username, string password, DateTime birthDate)
        {
            var texts = new[] { name, lastName, email, number, username, password };
            if (texts.Any(string.IsNullOrWhiteSpace))
            {
                return "Todos los campos son obligatorios.";
            }

            if (Validation.HasComma(texts))
            {
                return "Los campos no pueden tener comas.";
            }

            if (!IsValidEmail(email))
            {
                return "El correo no es válido.";
            }

            if (username.Trim().Length < 3 || username.Contains(' '))
            {
                return "El nombre de usuario necesita al menos 3 caracteres y no puede tener espacios.";
            }

            if (password.Length < 4)
            {
                return "La contraseña necesita al menos 4 caracteres.";
            }

            if (this.UsernameExists(username.Trim()))
            {
                return "Ese nombre de usuario ya está en uso.";
            }

            return IsValidNumber(number) ? ValidateAge(birthDate) : "El teléfono no es válido.";
        }

        private string? ValidateProfile(BasicUser user, string email, string number, string currentPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(number))
            {
                return "El correo y el teléfono son obligatorios.";
            }

            if (Validation.HasComma(email, number, newPassword))
            {
                return "Los campos no pueden tener comas.";
            }

            if (!IsValidEmail(email))
            {
                return "El correo no es válido.";
            }

            var emailTaken = this.InformationService.Users.Any(u => u.Id != user.Id && u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)) ||
                             this.InformationService.Trainers.Any(t => t.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));
            if (emailTaken)
            {
                return "Ese correo ya lo usa otra persona.";
            }

            if (!IsValidNumber(number.Trim()))
            {
                return "El teléfono no es válido.";
            }

            if (string.IsNullOrEmpty(newPassword))
            {
                return null;
            }

            if (user.Password != currentPassword)
            {
                return "La contraseña actual no es correcta.";
            }

            if (newPassword == currentPassword)
            {
                return "La contraseña nueva no puede ser igual a la actual.";
            }

            return newPassword.Length < 4 ? "La contraseña necesita al menos 4 caracteres." : null;
        }

        private bool UsernameExists(string username)
        {
            return this.InformationService.Users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)) ||
                   this.InformationService.Trainers.Any(t => t.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }
    }
}
