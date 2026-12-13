using FitCRModels;

namespace FitCRController
{
    /// <summary>Controlador del inicio y cierre de sesión.</summary>
    public class LoginController : BaseController
    {
        /// <summary>Crea el controlador.</summary>
        /// <param name="informationService">Servicio con los datos de la aplicación.</param>
        public LoginController(InformationService informationService)
            : base(informationService)
        {
        }

        /// <summary>Mensaje que explica por qué falló el último inicio de sesión, vacío si no ha fallado.</summary>
        public string LastError { get; private set; } = string.Empty;

        /// <summary>Inicia sesión de un usuario, un entrenador o un administrador con el nombre de usuario o el correo. Las cuentas de usuario desactivadas no pueden entrar.</summary>
        /// <param name="usernameOrEmail">Nombre de usuario o correo.</param>
        /// <param name="password">Contraseña.</param>
        /// <returns>True si las credenciales son válidas.</returns>
        public bool Login(string usernameOrEmail, string password)
        {
            this.LastError = string.Empty;
            if (string.IsNullOrWhiteSpace(usernameOrEmail) || string.IsNullOrWhiteSpace(password))
            {
                this.LastError = "Escribe tu usuario y tu contraseña.";
                return false;
            }

            var login = usernameOrEmail.Trim();
            var people = new List<Person>();
            people.AddRange(this.InformationService.Users);
            people.AddRange(this.InformationService.Trainers);
            people.AddRange(this.InformationService.Administrators);

            var person = people.FirstOrDefault(p =>
                (p.Username.Equals(login, StringComparison.OrdinalIgnoreCase) || p.Email.Equals(login, StringComparison.OrdinalIgnoreCase)) &&
                p.Password == password);

            if (person is BasicUser { IsActive: false })
            {
                this.InformationService.CurrentPerson = null;
                this.LastError = "Tu cuenta está desactivada. Habla con el administrador.";
                return false;
            }

            this.InformationService.CurrentPerson = person;
            this.LastError = person == null ? "Usuario o contraseña incorrectos." : string.Empty;
            return person != null;
        }

        /// <summary>Cierra la sesión de la persona actual.</summary>
        public void Logout()
        {
            this.InformationService.CurrentPerson = null;
        }
    }
}
