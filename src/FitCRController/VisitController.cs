using FitCRModels;

namespace FitCRController
{
    /// <summary>Controlador de las visitas de los usuarios al gimnasio.</summary>
    public class VisitController : BaseController
    {
        private const int VisitsForRest = 5;
        private const string RestMessage = "Descansa esta semana: ya acumulaste 5 visitas";

        private readonly NotificationController notificationController;
        private readonly GoalController goalController;
        private readonly BadgeController badgeController;

        /// <summary>Crea el controlador.</summary>
        /// <param name="informationService">Servicio con los datos de la aplicación.</param>
        /// <param name="notificationController">Se usa para avisar que debe descansar.</param>
        /// <param name="goalController">Se usa para revisar las metas de visitas.</param>
        /// <param name="badgeController">Se usa para actualizar las insignias de la vergüenza.</param>
        public VisitController(InformationService informationService, NotificationController notificationController, GoalController goalController, BadgeController badgeController)
            : base(informationService)
        {
            this.notificationController = notificationController;
            this.goalController = goalController;
            this.badgeController = badgeController;
        }

        /// <summary>Obtiene las visitas de un usuario, de la más nueva a la más vieja.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <returns>La lista de visitas.</returns>
        public List<Visit> GetVisits(string userId)
        {
            return this.InformationService.Visits
                .Where(v => v.UserId == userId)
                .OrderByDescending(v => v.Date)
                .ToList();
        }

        /// <summary>Registra la visita de hoy de un usuario. Con 5 visitas en la misma semana se le avisa que descanse. Después revisa las metas y las insignias.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <returns>El resultado de la operación con el identificador de la visita.</returns>
        public OperationResult RegisterVisit(string userId)
        {
            if (!this.InformationService.Users.Any(u => u.Id == userId))
            {
                return OperationResult.Fail("The user does not exist.");
            }

            var now = DateTime.Now;
            var today = now.Date;
            if (this.InformationService.Visits.Any(v => v.UserId == userId && v.Date.Date == today))
            {
                return OperationResult.Fail("The visit of today was already registered.");
            }

            var id = IdGenerator.Next("V", this.InformationService.Visits.Select(v => v.Id), 4);
            this.InformationService.Visits.Add(new Visit(id, userId, CsvFormat.DateAndTime(now)));
            this.InformationService.Save(this.InformationService.Visits);

            this.NotifyRestIfNeeded(userId, today);
            this.goalController.EvaluateGoals(userId);
            this.badgeController.RefreshShameBadges();
            return OperationResult.Ok("Visit registered.", id);
        }

        private void NotifyRestIfNeeded(string userId, DateTime today)
        {
            var weekStart = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
            var visitsInWeek = this.InformationService.Visits.Count(v => v.UserId == userId && v.Date.Date >= weekStart);
            var alreadyNotified = this.InformationService.Notifications.Any(n =>
                n.RecipientId == userId && n.Message == RestMessage && n.Date.Date >= weekStart);

            if (visitsInWeek >= VisitsForRest && !alreadyNotified)
            {
                this.notificationController.Add(userId, RestMessage);
            }
        }
    }
}
