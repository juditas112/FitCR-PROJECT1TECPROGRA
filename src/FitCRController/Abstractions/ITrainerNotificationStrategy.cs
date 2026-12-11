namespace FitCRController.Abstractions
{
    /// <summary>Interfaz del patrón Strategy para los avisos de un entrenador. Cada tipo de aviso implementa su propia forma de crear mensajes. NotificationController es el contexto y solo habla con esta interfaz, así que un aviso nuevo solo necesita una clase nueva.</summary>
    public interface ITrainerNotificationStrategy
    {
        /// <summary>Crea los mensajes que le tocan a un entrenador hoy.</summary>
        /// <param name="trainerId">Identificador del entrenador que recibe los mensajes.</param>
        /// <param name="informationService">Servicio con los datos para armar los mensajes.</param>
        /// <returns>El texto de cada aviso, o una lista vacía si no hay nada que avisar.</returns>
        public IEnumerable<string> GetMessages(string trainerId, InformationService informationService);
    }
}
