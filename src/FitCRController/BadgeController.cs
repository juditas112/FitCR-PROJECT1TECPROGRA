using FitCRController.Abstractions;
using FitCRModels;
using FitCRModels.Enums;

namespace FitCRController
{
    /// <summary>Controlador de las insignias de los usuarios, tanto las de logro como las de la vergüenza. Es el contexto del patrón Strategy: las insignias de la vergüenza salen de objetos IShameBadgeStrategy.</summary>
    public class BadgeController : BaseController
    {
        private readonly NotificationController notificationController;
        private readonly List<IShameBadgeStrategy> strategies;

        /// <summary>Crea el controlador con las estrategias que va a usar.</summary>
        /// <param name="informationService">Datos compartidos del sistema.</param>
        /// <param name="notificationController">Se usa para avisarle al usuario cuando recibe una insignia.</param>
        /// <param name="strategies">Una estrategia por cada insignia de la vergüenza, que recibe del cliente (ControllerContainer).</param>
        public BadgeController(InformationService informationService, NotificationController notificationController, IEnumerable<IShameBadgeStrategy> strategies)
            : base(informationService)
        {
            this.notificationController = notificationController;
            this.strategies = strategies.ToList();
        }

        /// <summary>Obtiene las insignias de un usuario, de la más nueva a la más vieja.</summary>
        public List<Badge> GetBadges(string userId)
        {
            return this.InformationService.Badges
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.Date)
                .ThenByDescending(b => b.Id)
                .ToList();
        }

        /// <summary>Le da una insignia de logro a un usuario. Cada usuario recibe cada una de estas insignias una sola vez.</summary>
        public void AwardAchievementBadge(string userId, string badgeName)
        {
            if (this.HasBadge(userId, badgeName))
            {
                return;
            }

            this.AddBadge(userId, BadgeType.Achievement, badgeName);
            this.InformationService.Save(this.InformationService.Badges);
            this.notificationController.Add(userId, $"Has ganado la insignia: {badgeName}");
        }

        /// <summary>Recalcula las insignias de la vergüenza usando las estrategias. Da las nuevas y quita las que ya no corresponden.</summary>
        public void RefreshShameBadges()
        {
            var shouldHave = this.strategies
                .SelectMany(strategy => strategy.GetUserIds(this.InformationService).Select(userId => (UserId: userId, Name: strategy.BadgeName)))
                .ToHashSet();
            var shameNames = this.strategies.Select(strategy => strategy.BadgeName).ToHashSet();

            var removed = this.InformationService.Badges.RemoveAll(b =>
                b.BadgeType == BadgeType.Shame && shameNames.Contains(b.Name) && !shouldHave.Contains((b.UserId, b.Name)));

            var missing = shouldHave.Where(pair => !this.HasBadge(pair.UserId, pair.Name)).ToList();
            foreach (var pair in missing)
            {
                this.AddBadge(pair.UserId, BadgeType.Shame, pair.Name);
                this.notificationController.Add(pair.UserId, $"Insignia de la verguenza: {pair.Name}");
            }

            if (removed > 0 || missing.Count > 0)
            {
                this.InformationService.Save(this.InformationService.Badges);
            }
        }

        private bool HasBadge(string userId, string badgeName)
        {
            return this.InformationService.Badges.Any(b => b.UserId == userId && b.Name == badgeName);
        }

        private void AddBadge(string userId, BadgeType type, string name)
        {
            var id = IdGenerator.Next("B", this.InformationService.Badges.Select(b => b.Id), 3);
            this.InformationService.Badges.Add(new Badge(id, userId, CsvFormat.Code(type), name, CsvFormat.Date(DateTime.Today)));
        }
    }
}
