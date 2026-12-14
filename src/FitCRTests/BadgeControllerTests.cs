using FitCRModels;
using FitCRModels.Enums;
using FitCRTests.Helpers;

namespace FitCRTests
{
    /// <summary>insignias de logro y de la vergüenza.</summary>
    public class BadgeControllerTests
    {
        /// <summary>dar una insignia de logro la guarda y avisa al usuario.</summary>
        [Fact]
        public void AwardAchievementBadge_AddsBadgeAndNotifies()
        {
            var controllers = TestWorld.Create();

            controllers.Badges.AwardAchievementBadge(TestWorld.UserId, "meta cumplida");

            Assert.Single(controllers.Badges.GetBadges(TestWorld.UserId));
            Assert.Contains(controllers.Notifications.GetNotifications(TestWorld.UserId), n => n.Message.Equals("has ganado la insignia: meta cumplida", StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>La misma insignia de logro solo se da una vez.</summary>
        [Fact]
        public void AwardAchievementBadge_Twice_OnlyOneBadge()
        {
            var controllers = TestWorld.Create();

            controllers.Badges.AwardAchievementBadge(TestWorld.UserId, "meta cumplida");
            controllers.Badges.AwardAchievementBadge(TestWorld.UserId, "meta cumplida");

            Assert.Single(controllers.Badges.GetBadges(TestWorld.UserId));
        }

        /// <summary>Quien no ha tenido progreso recibe la insignia de la vergüenza.</summary>
        [Fact]
        public void RefreshShameBadges_NoProgress_GivesBadge()
        {
            var controllers = TestWorld.Create();

            controllers.Badges.RefreshShameBadges();

            Assert.Contains(controllers.Badges.GetBadges(TestWorld.UserId), b => b.Name.Equals("sin agregar progreso", StringComparison.OrdinalIgnoreCase) && b.BadgeType == BadgeType.Shame);
        }

        /// <summary>Si el usuario tiene una medición lograda pierde la insignia de la vergüenza.</summary>
        [Fact]
        public void RefreshShameBadges_AfterMeasurement_RemovesBadge()
        {
            var controllers = TestWorld.Create();
            controllers.Badges.RefreshShameBadges();
            controllers.InformationService.Measurements.Add(new Measurement("M0001", TestWorld.UserId, DateTime.Today.ToString("yyyy-MM-dd"), "80", "20", "35"));

            controllers.Badges.RefreshShameBadges();

            Assert.DoesNotContain(controllers.Badges.GetBadges(TestWorld.UserId), b => b.Name.Equals("sin agregar progreso", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(controllers.Badges.GetBadges(TestWorld.OtherUserId), b => b.Name.Equals("sin agregar progreso", StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Una meta vencida y sin cumplir da la insignia de objetivo no cumplido.</summary>
        [Fact]
        public void RefreshShameBadges_MissedGoal_GivesBadge()
        {
            var controllers = TestWorld.Create();
            controllers.InformationService.Goals.Add(new Goal("O001", TestWorld.UserId, "2", "5", "2020-01-01", "False"));

            controllers.Badges.RefreshShameBadges();

            Assert.Contains(controllers.Badges.GetBadges(TestWorld.UserId), b => b.Name.Equals("objetivo no cumplido", StringComparison.OrdinalIgnoreCase));
            Assert.DoesNotContain(controllers.Badges.GetBadges(TestWorld.OtherUserId), b => b.Name.Equals("objetivo no cumplido", StringComparison.OrdinalIgnoreCase));
        }
    }
}