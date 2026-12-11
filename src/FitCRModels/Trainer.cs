using System.Globalization;
using FitCRModels.Enums;

namespace FitCRModels
{
    /// <summary>Representa a un entrenador, que puede ser personal o del gimnasio. Hereda los datos comunes de Person.</summary>
    public class Trainer : Person
    {
        /// <summary>Crea un entrenador a partir de los textos de una línea del archivo.</summary>
        /// <param name="id">Identificador del entrenador.</param>
        /// <param name="name">Nombre.</param>
        /// <param name="lastName">Apellidos.</param>
        /// <param name="email">Correo electrónico.</param>
        /// <param name="number">Número de teléfono.</param>
        /// <param name="username">Nombre de usuario para entrar.</param>
        /// <param name="password">Contraseña.</param>
        /// <param name="role">Rol como número.</param>
        /// <param name="trainerType">Tipo de entrenador como número (0 personal, 1 del gimnasio).</param>
        public Trainer(string id, string name, string lastName, string email, string number, string username, string password, string role, string trainerType)
            : base(id, name, lastName, email, number, username, password, role)
        {
            this.TrainerType = (TrainerType)int.Parse(trainerType, CultureInfo.InvariantCulture);
        }

        /// <summary>Indica si el entrenador es personal o del gimnasio.</summary>
        public TrainerType TrainerType { get; set; }

        /// <summary>Convierte al entrenador en la línea que se guarda en el archivo.</summary>
        /// <returns>La línea separada por comas.</returns>
        public override string ToString()
        {
            return $"{this.PersonToString()},{string.Join(",", new object[] { (int)this.TrainerType })}";
        }
    }
}
