using FitCRController.Abstractions;

namespace FitCRController.Strategies
{
    /// <summary>Estrategia concreta de avisos del entrenador. Avisa cuando se acerca la próxima medición de un usuario, que le toca 30 días después de la última.</summary>
    public class MeasurementDueStrategy : ITrainerNotificationStrategy
    {
        private const int IntervalDays = 30;
        private const int WarningDays = 5;

        /// <summary>Crea los mensajes para el entrenador. Recibe el identificador del entrenador y el servicio de información con los datos.</summary>
        public IEnumerable<string> GetMessages(string trainerId, InformationService informationService)
        {
            var limit = DateTime.Today.AddDays(WarningDays);
            return informationService.Users
                .Where(u => u.TrainerId == trainerId)
                .Select(u => (User: u, Due: GetDueDate(u.Id, informationService)))
                .Where(item => item.Due <= limit)
                .Select(item => $"La medicion de {item.User.Name} {item.User.LastName} esta cerca. Le toca el {item.Due:yyyy-MM-dd}.")
                .ToList();
        }

        private static DateTime GetDueDate(string userId, InformationService informationService)
        {
            var last = informationService.GetLastMeasurement(userId);
            return last == null ? DateTime.Today : last.Date.Date.AddDays(IntervalDays);
        }
    }
}
