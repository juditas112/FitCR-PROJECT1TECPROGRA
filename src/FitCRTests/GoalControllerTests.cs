using FitCRModels;
using FitCRModels.Enums;
using FitCRTests.Helpers;

namespace FitCRTests
{
    /// <summary>metas y estrategia de cada tipo de meta.</summary>
    public class GoalControllerTests
    {
        /// <summary>una meta válida se agrega.</summary>
        [Fact]
        public void AddGoal_ValidData_AddsGoal()
        {
            var controllers = TestWorld.Create();

            var result = controllers.Goals.AddGoal(TestWorld.UserId, GoalType.Visits, 10, DateTime.Today.AddDays(30), "Ir más al gym");

            Assert.True(result.Success);
            Assert.Equal("O001", result.Id);
            Assert.Equal("Ir más al gym", controllers.Goals.GetGoals(TestWorld.UserId)[0].Description);
        }

        /// <summary>el valor de la meta tiene que ser mayor que cero.</summary>
        [Fact]
        public void AddGoal_ZeroTarget_ReturnsError()
        {
            var controllers = TestWorld.Create();

            var result = controllers.Goals.AddGoal(TestWorld.UserId, GoalType.Visits, 0, DateTime.Today.AddDays(30));

            Assert.False(result.Success);
            Assert.Equal("el valor de la meta debe ser mayor que cero.", result.Message, ignoreCase: true);
        }

        /// <summary>la fecha límite tiene que ser futura.</summary>
        [Fact]
        public void AddGoal_PastDeadline_ReturnsError()
        {
            var controllers = TestWorld.Create();

            var result = controllers.Goals.AddGoal(TestWorld.UserId, GoalType.Visits, 10, DateTime.Today);

            Assert.False(result.Success);
            Assert.Equal("La fecha límite debe ser una fecha futura.", result.Message);
        }


        /// <summary>la meta de un usuario que no esta registrado, se rechaza.</summary>
        [Fact]
        public void AddGoal_UnknownUser_ReturnsError()
        {
            var controllers = TestWorld.Create();

            var result = controllers.Goals.AddGoal("U0000", GoalType.Visits, 10, DateTime.Today.AddDays(30));

            Assert.False(result.Success);
            Assert.Equal("El usuario no existe.", result.Message);
        }

        /// <summary>u metaa que esta cumplida con los datos actuales no se acepta.</summary>
        [Fact]
        public void AddGoal_AlreadyReached_ReturnsError()
        {
            var controllers = TestWorld.Create();
            controllers.InformationService.Measurements.Add(new Measurement("M0001", TestWorld.UserId, "2026-01-01", "80", "20", "40"));

            var result = controllers.Goals.AddGoal(TestWorld.UserId, GoalType.Muscle, 30, DateTime.Today.AddDays(30));

            Assert.False(result.Success);
            Assert.StartsWith("con tus datos actuales", result.Message, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>una meta de grasa se cumple cuando la última medición logra bajar ese %.</summary>
        [Fact]
        public void EvaluateGoals_FatGoalReached_MarksAchieved()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "trainer001", "pass001");
            controllers.Measurements.AddMeasurement(TestWorld.UserId, DateTime.Today.AddDays(-10), 80, 25, 35);
            controllers.Goals.AddGoal(TestWorld.UserId, GoalType.Fat, 20, DateTime.Today.AddDays(30));

            controllers.Measurements.AddMeasurement(TestWorld.UserId, DateTime.Today, 78, 19, 35);

            Assert.True(controllers.Goals.GetGoals(TestWorld.UserId)[0].IsAchieved);
        }

        /// <summary>una meta de musculatura se cumple cuando la última medición llega a ese valor.</summary>
        [Fact]
        public void EvaluateGoals_MuscleGoalReached_MarksAchieved()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "trainer001", "pass001");
            controllers.Measurements.AddMeasurement(TestWorld.UserId, DateTime.Today.AddDays(-10), 80, 25, 30);
            controllers.Goals.AddGoal(TestWorld.UserId, GoalType.Muscle, 35, DateTime.Today.AddDays(30));

            controllers.Measurements.AddMeasurement(TestWorld.UserId, DateTime.Today, 80, 22, 36);

            Assert.True(controllers.Goals.GetGoals(TestWorld.UserId)[0].IsAchieved);
        }

    }
}