using FitCRController.Abstractions;

namespace FitCRController.Strategies
{
    /// <summary>Estrategia concreta de avisos del entrenador. Avisa cuando una rutina vence en los próximos 7 días.</summary>
    public class ExpiringRoutineStrategy : ITrainerNotificationStrategy
    {
        private const int WarningDays = 7;

        /// <summary>Crea los mensajes para el entrenador. Recibe el identificador del entrenador y el servicio de información con los datos.</summary>
        public IEnumerable<string> GetMessages(string trainerId, InformationService informationService)
        {
            var today = DateTime.Today;
            return informationService.Routines
                .Where(r => r.TrainerId == trainerId && r.EndDate.Date >= today && r.EndDate.Date <= today.AddDays(WarningDays))
                .Join(
                    informationService.Users,
                    routine => routine.UserId,
                    user => user.Id,
                    (routine, user) => $"La rutina de {user.Name} {user.LastName} vence el {routine.EndDate:yyyy-MM-dd}. Hay que cargar la nueva.")
                .ToList();
        }
    }
}
