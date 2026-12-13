namespace FitCRModels
{
    /// <summary>Representa al administrador del gimnasio, que cobra las mensualidades y da mantenimiento a los usuarios. Hereda los datos comunes de Person.</summary>
    public class Administrator : Person
    {
        /// <summary>Crea un administrador a partir de los textos de una línea del archivo.</summary>
        /// <param name="id">Identificador del administrador.</param>
        /// <param name="name">Nombre.</param>
        /// <param name="lastName">Apellidos.</param>
        /// <param name="email">Correo electrónico.</param>
        /// <param name="number">Número de teléfono.</param>
        /// <param name="username">Nombre de usuario para entrar.</param>
        /// <param name="password">Contraseña.</param>
        /// <param name="role">Rol como número.</param>
        public Administrator(string id, string name, string lastName, string email, string number, string username, string password, string role)
            : base(id, name, lastName, email, number, username, password, role)
        {
        }

        /// <summary>Convierte el administrador en la línea que se guarda en el archivo.</summary>
        /// <returns>Los datos separados por comas.</returns>
        public override string ToString()
        {
            return this.PersonToString();
        }
    }
}
