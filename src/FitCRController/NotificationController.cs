using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>Controlador de la línea de tiempo de notificaciones de usuarios y entrenadores. Es el contexto del patrón Strategy: los avisos de los entrenadores salen de objetos ITrainerNotificationStrategy.</summary>
    public class NotificationController : BaseController
    {
        private readonly List<ITrainerNotificationStrategy> strategies;

        /// <summary>Crea el controlador con las estrategias que va a usar.</summary>
        /// <param name="informationService">Datos compartidos del sistema.</param>
        /// <param name="strategies">Una estrategia por cada tipo de aviso del entrenador, que recibe del cliente (ControllerContainer).</param>
        public NotificationController(InformationService informationService, IEnumerable<ITrainerNotificationStrategy> strategies)
            : base(informationService)
        {
            this.strategies = strategies.ToList();
        }

        /// <summary>Obtiene la línea de tiempo de una persona, de la notificación más nueva a la más vieja.</summary>
        public List<Notification> GetNotifications(string recipientId)
        {
            return this.InformationService.Notifications
                .Where(n => n.RecipientId == recipientId)
                .OrderByDescending(n => n.Date)
                .ThenByDescending(n => n.Id)
                .ToList();
        }

        /// <summary>Agrega una notificación a la línea de tiempo de una persona y la guarda.</summary>
        public void Add(string recipientId, string message)
        {
            this.AddWithoutSaving(recipientId, message);
            this.InformationService.Save(this.InformationService.Notifications);
        }

        /// <summary>Crea los avisos de un entrenador usando las estrategias. Un aviso no se vuelve a crear si ya existe. Devuelve cuántos se crearon.</summary>
        public int GenerateTrainerNotifications(string trainerId)
        {
            var created = 0;
            foreach (var message in this.strategies.SelectMany(strategy => strategy.GetMessages(trainerId, this.InformationService)))
            {
                created += this.AddIfMissing(trainerId, message) ? 1 : 0;
            }

            if (created > 0)
            {
                this.InformationService.Save(this.InformationService.Notifications);
            }

            return created;
        }

        private static string CleanMessage(string message)
        {
            return message.Replace(',', ';');
        }

        private bool AddIfMissing(string recipientId, string message)
        {
            var clean = CleanMessage(message);
            if (this.InformationService.Notifications.Any(n => n.RecipientId == recipientId && n.Message == clean))
            {
                return false;
            }

            this.AddWithoutSaving(recipientId, clean);
            return true;
        }

        private void AddWithoutSaving(string recipientId, string message)
        {
            var id = IdGenerator.Next("N", this.InformationService.Notifications.Select(n => n.Id), 4);
            this.InformationService.Notifications.Add(new Notification(id, recipientId, CleanMessage(message), CsvFormat.Date(DateTime.Today)));
        }
    }
}
