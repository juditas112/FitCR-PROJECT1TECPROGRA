using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>Controlador de la línea de tiempo de notificaciones de usuarios y entrenadores. Es el contexto del patrón Strategy: los avisos de los entrenadores salen de objetos ITrainerNotificationStrategy y los de los usuarios de objetos IUserNotificationStrategy.</summary>
    public class NotificationController : BaseController
    {
        private readonly List<ITrainerNotificationStrategy> trainerStrategies;
        private readonly List<IUserNotificationStrategy> userStrategies;

        /// <summary>Crea el controlador con las estrategias que va a usar.</summary>
        /// <param name="informationService">Datos compartidos del sistema.</param>
        /// <param name="trainerStrategies">Una estrategia por cada tipo de aviso del entrenador, que recibe del cliente (ControllerContainer).</param>
        /// <param name="userStrategies">Una estrategia por cada tipo de aviso del usuario, que recibe del cliente (ControllerContainer).</param>
        public NotificationController(InformationService informationService, IEnumerable<ITrainerNotificationStrategy> trainerStrategies, IEnumerable<IUserNotificationStrategy> userStrategies)
            : base(informationService)
        {
            this.trainerStrategies = trainerStrategies.ToList();
            this.userStrategies = userStrategies.ToList();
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
            return this.SaveIfMissing(trainerId, this.trainerStrategies.SelectMany(strategy => strategy.GetMessages(trainerId, this.InformationService)));
        }

        /// <summary>Crea los avisos de un usuario usando las estrategias, por ejemplo el de la mensualidad por vencer. Un aviso no se vuelve a crear si ya existe. Devuelve cuántos se crearon.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <returns>La cantidad de avisos nuevos.</returns>
        public int GenerateUserNotifications(string userId)
        {
            return this.SaveIfMissing(userId, this.userStrategies.SelectMany(strategy => strategy.GetMessages(userId, this.InformationService)));
        }

        private int SaveIfMissing(string recipientId, IEnumerable<string> messages)
        {
            var created = 0;
            foreach (var message in messages)
            {
                created += this.AddIfMissing(recipientId, message) ? 1 : 0;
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
