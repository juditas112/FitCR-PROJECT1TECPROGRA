namespace FitCRModels.Enums
{
    /// <summary>Define los roles que existen en la aplicación.</summary>
    public enum Role
    {
        /// <summary>Usuario que sigue sus rutinas.</summary>
        BasicUser = 0,

        /// <summary>Entrenador que atiende a los usuarios.</summary>
        Trainer = 1,

        /// <summary>Administrador que cobra las mensualidades y da mantenimiento a los usuarios.</summary>
        Admin = 2
    }
}
