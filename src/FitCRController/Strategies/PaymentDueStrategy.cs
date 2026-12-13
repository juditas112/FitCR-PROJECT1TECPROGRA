using FitCRController.Abstractions;

namespace FitCRController.Strategies
{
    /// <summary>Estrategia concreta de avisos del usuario. Avisa que la mensualidad está por vencer, con 7 días de anticipación (más de los 5 que pide el enunciado).</summary>
    public class PaymentDueStrategy : IUserNotificationStrategy
    {
        private const int ReminderDays = 7;

        /// <summary>Crea los mensajes de las mensualidades pendientes que vencen en los próximos días. Recibe el identificador del usuario y el servicio de información con los datos.</summary>
        public IEnumerable<string> GetMessages(string userId, InformationService informationService)
        {
            var today = DateTime.Today;
            return informationService.Payments
                .Where(p => p.UserId == userId && !p.IsPaid && p.DueDate.Date >= today && p.DueDate.Date <= today.AddDays(ReminderDays))
                .Select(p => $"Tu mensualidad de {PaymentController.GetMonthName(p.Month)} vence el {CsvFormat.Date(p.DueDate)}. Recuerda pagarla a tiempo.")
                .ToList();
        }
    }
}
