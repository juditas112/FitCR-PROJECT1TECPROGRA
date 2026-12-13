using System.Globalization;

namespace FitCRModels
{
    /// <summary>Representa al usuario que usa la aplicación para seguir sus rutinas. Hereda los datos comunes de Person.</summary>
    public class BasicUser : Person
    {
        /// <summary>Crea un usuario básico a partir de los textos de una línea del archivo.</summary>
        /// <param name="id">Identificador del usuario.</param>
        /// <param name="name">Nombre.</param>
        /// <param name="lastName">Apellidos.</param>
        /// <param name="email">Correo electrónico.</param>
        /// <param name="number">Número de teléfono.</param>
        /// <param name="username">Nombre de usuario para entrar.</param>
        /// <param name="password">Contraseña.</param>
        /// <param name="role">Rol como número.</param>
        /// <param name="birthDate">Fecha de nacimiento.</param>
        /// <param name="weight">Peso en kilogramos.</param>
        /// <param name="height">Estatura en metros.</param>
        /// <param name="trainerId">Identificador del entrenador asignado.</param>
        public BasicUser(string id, string name, string lastName, string email, string number, string username, string password, string role, string birthDate, string weight, string height, string trainerId)
            : this(id, name, lastName, email, number, username, password, role, birthDate, weight, height, trainerId, bool.TrueString)
        {
        }

        /// <summary>Crea un usuario básico a partir de los textos de una línea del archivo, indicando si la cuenta está activa.</summary>
        /// <param name="id">Identificador del usuario.</param>
        /// <param name="name">Nombre.</param>
        /// <param name="lastName">Apellidos.</param>
        /// <param name="email">Correo electrónico.</param>
        /// <param name="number">Número de teléfono.</param>
        /// <param name="username">Nombre de usuario para entrar.</param>
        /// <param name="password">Contraseña.</param>
        /// <param name="role">Rol como número.</param>
        /// <param name="birthDate">Fecha de nacimiento.</param>
        /// <param name="weight">Peso en kilogramos.</param>
        /// <param name="height">Estatura en metros.</param>
        /// <param name="trainerId">Identificador del entrenador asignado.</param>
        /// <param name="isActive">Indica si la cuenta está activa (true o false).</param>
        public BasicUser(string id, string name, string lastName, string email, string number, string username, string password, string role, string birthDate, string weight, string height, string trainerId, string isActive)
            : base(id, name, lastName, email, number, username, password, role)
        {
            this.BirthDate = DateTime.Parse(birthDate, CultureInfo.InvariantCulture);
            this.Weight = double.Parse(weight, CultureInfo.InvariantCulture);
            this.Height = double.Parse(height, CultureInfo.InvariantCulture);
            this.TrainerId = trainerId;
            this.IsActive = bool.Parse(isActive);
        }

        /// <summary>Fecha de nacimiento del usuario.</summary>
        public DateTime BirthDate { get; set; }

        /// <summary>Peso del usuario en kilogramos.</summary>
        public double Weight { get; set; }

        /// <summary>Estatura del usuario en metros.</summary>
        public double Height { get; set; }

        /// <summary>Identificador del entrenador que atiende al usuario.</summary>
        public string TrainerId { get; set; }

        /// <summary>Indica si la cuenta está activa. Una cuenta desactivada no puede iniciar sesión.</summary>
        public bool IsActive { get; set; }

        /// <summary>Edad actual del usuario en años, calculada con la fecha de nacimiento.</summary>
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - this.BirthDate.Year;

                if (this.BirthDate.Date > today.AddYears(-age))
                {
                    age--;
                }

                return age;
            }
        }

        /// <summary>Índice de masa corporal (peso entre estatura al cuadrado). Es 0 si la estatura no es válida.</summary>
        public double Bmi
        {
            get
            {
                if (this.Height <= 0)
                {
                    return 0;
                }

                return Math.Round(this.Weight / (this.Height * this.Height), 2);
            }
        }

        /// <summary>Convierte al usuario en la línea que se guarda en el archivo.</summary>
        /// <returns>La línea separada por comas.</returns>
        public override string ToString()
        {
            return $"{this.PersonToString()},{string.Join(",", new object[] { this.BirthDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), this.Weight.ToString(CultureInfo.InvariantCulture), this.Height.ToString(CultureInfo.InvariantCulture), this.TrainerId, this.IsActive })}";
        }
    }
}
