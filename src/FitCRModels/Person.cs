using FitCRModels.Enums;
using System.Globalization;

namespace FitCRModels
{
    /// <summary>Clase base abstracta de una persona. De ella heredan los usuarios y los entrenadores del gimnasio.</summary>
    public abstract class Person
    {
        /// <summary>Guarda los datos que comparten todas las personas. Solo la usan las clases hijas.</summary>
        /// <param name="id">Identificador de la persona.</param>
        /// <param name="name">Nombre.</param>
        /// <param name="lastName">Apellidos.</param>
        /// <param name="email">Correo electrónico.</param>
        /// <param name="number">Número de teléfono.</param>
        /// <param name="username">Nombre de usuario para entrar.</param>
        /// <param name="password">Contraseña.</param>
        /// <param name="role">Rol como número (0 usuario, 1 entrenador).</param>
        protected Person(string id, string name, string lastName, string email, string number, string username, string password, string role)
        {
            this.Id = id;
            this.Name = name;
            this.LastName = lastName;
            this.Email = email;
            this.Number = new PhoneNumber(number);
            this.Username = username;
            this.Password = password;
            this.Role = (Role)int.Parse(role, CultureInfo.InvariantCulture);
        }

        /// <summary>Identificador único de la persona.</summary>
        public string Id { get; set; }

        /// <summary>Nombre de la persona.</summary>
        public string Name { get; set; }

        /// <summary>Apellidos de la persona.</summary>
        public string LastName { get; set; }

        /// <summary>Correo electrónico.</summary>
        public string Email { get; set; }

        /// <summary>Número de teléfono con su código de país.</summary>
        public PhoneNumber Number { get; set; }

        /// <summary>Nombre de usuario para iniciar sesión.</summary>
        public string Username { get; set; }

        /// <summary>Contraseña para iniciar sesión.</summary>
        public string Password { get; set; }

        /// <summary>Rol de la persona en la aplicación.</summary>
        public Role Role { get; set; }

        /// <summary>Arma la parte de la línea del archivo que es igual para todas las personas. Las clases hijas le agregan sus propios datos.</summary>
        /// <returns>Los datos comunes separados por comas.</returns>
        protected string PersonToString()
        {
            return string.Join(",", this.Id, this.Name, this.LastName, this.Email, this.Number, this.Username, this.Password, (int)this.Role);
        }
    }
}
