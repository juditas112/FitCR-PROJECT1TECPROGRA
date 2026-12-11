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

        /// <summary>Inicia sesión de un usuario o de un entrenador con el nombre de usuario o el correo.</summary>
        /// <param name="usernameOrEmail">Nombre de usuario o correo.</param>
        /// <param name="password">Contraseña.</param>
        /// <returns>True si las credenciales son válidas.</returns>
        public bool Login(string usernameOrEmail, string password)
        {
            if (string.IsNullOrWhiteSpace(usernameOrEmail) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            var login = usernameOrEmail.Trim();
            var people = new List<Person>();
            people.AddRange(this.InformationService.Users);
            people.AddRange(this.InformationService.Trainers);

            var person = people.FirstOrDefault(p =>
                (p.Username.Equals(login, StringComparison.OrdinalIgnoreCase) || p.Email.Equals(login, StringComparison.OrdinalIgnoreCase)) &&
                p.Password == password);

            this.InformationService.CurrentPerson = person;
            return person != null;
        }

        /// <summary>Cierra la sesión de la persona actual.</summary>
        public void Logout()
        {
            this.InformationService.CurrentPerson = null;
        }
    }
}
