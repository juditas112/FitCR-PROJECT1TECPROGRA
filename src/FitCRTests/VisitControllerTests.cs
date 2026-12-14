using FitCRModels;
using FitCRModels.Enums;
using FitCRTests.Helpers;

namespace FitCRTests
{
    /// <summary>visitas al gimnasio.</summary>
    public class VisitControllerTests
    {
        /// <summary>registra la visita de hoy.</summary>
        [Fact]
        public void RegisterVisit_FirstTimeToday_Succeeds()
        {
            var controllers = TestWorld.Create();

            var result = controllers.Visits.RegisterVisit(TestWorld.UserId);

            Assert.True(result.Success);
            Assert.Single(controllers.Visits.GetVisits(TestWorld.UserId));
        }

        /// <summary>no se puede registrar dos visitas el mismo día.</summary>
        [Fact]
        public void RegisterVisit_TwiceSameDay_ReturnsError()
        {
            var controllers = TestWorld.Create();
            controllers.Visits.RegisterVisit(TestWorld.UserId);

            var result = controllers.Visits.RegisterVisit(TestWorld.UserId);

            Assert.False(result.Success);
            Assert.Equal("la visita de hoy ya fue registrada.", result.Message, ignoreCase: true);
        }

        /// <summary>un usuario que no existe no puede regstrar una visita.</summary>
        [Fact]
        public void RegisterVisit_UnknownUser_ReturnsError()
        {
            var controllers = TestWorld.Create();

            var result = controllers.Visits.RegisterVisit("U0000");

            Assert.False(result.Success);
            Assert.Equal("El usuario no existe.", result.Message);
        }

        /// <summary>kas visitas se ven de la mas reciente ala más antigua.</summary>
        [Fact]
        public void GetVisits_ReturnsNewestFirst()
        {
            var controllers = TestWorld.Create();
            controllers.InformationService.Visits.Add(new Visit("V0001", TestWorld.UserId, "2026-12-1 8:00"));
            controllers.InformationService.Visits.Add(new Visit("V0002", TestWorld.UserId, "2026-12-2 10:00"));

            var visits = controllers.Visits.GetVisits(TestWorld.UserId);

            Assert.Equal("V0002", visits[0].Id);
        }

        /// <summary>al llegar a una cantidad de visitias, se cumple una meta y se le da una insignia.</summary>
        [Fact]
        public void RegisterVisit_ReachesVisitsGoal_AwardsBadge()
        {
            var controllers = TestWorld.Create();
            controllers.Goals.AddGoal(TestWorld.UserId, GoalType.Visits, 1, DateTime.Today.AddDays(7));

            controllers.Visits.RegisterVisit(TestWorld.UserId);

            Assert.True(controllers.Goals.GetGoals(TestWorld.UserId)[0].IsAchieved);
            Assert.Contains(controllers.Badges.GetBadges(TestWorld.UserId), b => b.Name == "Meta de visitas cumplida");
        }
    }
}