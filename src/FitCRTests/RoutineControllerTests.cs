using FitCRTests.Helpers;

namespace FitCRTests
{
    /// <summary>pruebas de rutinas solo para entranadores.</summary>
    public class RoutineControllerTests
    {
        /// <summary>el entrenador agrega una rutina y el usuario recibe una notificación.</summary>
        [Fact]
        public void AddRoutine_AsTrainer_AddsRoutineAndNotifies()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "trainer001", "pass001");

            var result = controllers.Routines.AddRoutine(TestWorld.TrainerId, TestWorld.UserId, DateTime.Today, DateTime.Today.AddDays(30));

            Assert.True(result.Success);
            Assert.Equal("R001", result.Id);
            Assert.Contains(controllers.Notifications.GetNotifications(TestWorld.UserId), n => n.Message == "Nueva rutina agregada");
        }

        /// <summary>solo el entrenador puede agrenar rutinas.</summary>
        [Fact]
        public void AddRoutine_NotTrainer_ReturnsError()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "user001", "pass001");

            var result = controllers.Routines.AddRoutine(TestWorld.TrainerId, TestWorld.UserId, DateTime.Today, DateTime.Today.AddDays(30));

            Assert.False(result.Success);
            Assert.Equal("solo un entrenador puede hacer esta operación.", result.Message, ignoreCase: true);
        }

        /// <summary>la fecha final no puede ser antes que la de inicio.</summary>
        [Fact]
        public void AddRoutine_EndBeforeStart_ReturnsError()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "trainer001", "pass001");

            var result = controllers.Routines.AddRoutine(TestWorld.TrainerId, TestWorld.UserId, DateTime.Today, DateTime.Today.AddDays(-1));

            Assert.False(result.Success);
            Assert.Equal("la fecha final no puede ser anterior a la fecha de inicio.", result.Message, ignoreCase: true);
        }

    
        /// <summary>el entrendor puede cambiar las fechas de una rutina.</summary>
        [Fact]
        public void UpdateRoutine_ChangesDates()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "trainer001", "pass001");
            var routineId = controllers.Routines.AddRoutine(TestWorld.TrainerId, TestWorld.UserId, DateTime.Today, DateTime.Today.AddDays(30)).Id;

            var result = controllers.Routines.UpdateRoutine(routineId, DateTime.Today, DateTime.Today.AddDays(60));

            Assert.True(result.Success);
            Assert.Equal(DateTime.Today.AddDays(60), controllers.Routines.GetRoutines(TestWorld.UserId)[0].EndDate);
        }

        /// <summary>si se boora una rutina también se borran sus ejercicios.</summary>
        [Fact]
        public void DeleteRoutine_AlsoDeletesExercises()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "trainer001", "pass001");
            var routineId = controllers.Routines.AddRoutine(TestWorld.TrainerId, TestWorld.UserId, DateTime.Today, DateTime.Today.AddDays(30)).Id;
            controllers.Routines.AddExercise(routineId, "pressinclinado", 3, 10, 40);

            var result = controllers.Routines.DeleteRoutine(routineId);

            Assert.True(result.Success);
            Assert.Empty(controllers.Routines.GetExercises(routineId));
        }

    

        /// <summary>Los datos malos de un ejercicio se rechazan con su mensaje.</summary>
        [Theory]
        [InlineData("", 3, 10, 40, "El nombre es obligatorio y no puede tener comas.")]
        [InlineData("Sentadilla,pesada", 3, 10, 40, "El nombre es obligatorio y no puede tener comas.")]
        [InlineData("Sentadilla", 0, 10, 40, "Las series y las repeticiones deben ser mayores que cero.")]
        [InlineData("Sentadilla", 3, 0, 40, "Las series y las repeticiones deben ser mayores que cero.")]
        [InlineData("Sentadilla", 3, 10, -5, "El peso no puede ser negativo.")]
        public void AddExercise_InvalidData_ReturnsError(string name, int sets, int repetitions, double weight, string expectedMessage)
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "trainer001", "pass001");
            var routineId = controllers.Routines.AddRoutine(TestWorld.TrainerId, TestWorld.UserId, DateTime.Today, DateTime.Today.AddDays(30)).Id;

            var result = controllers.Routines.AddExercise(routineId, name, sets, repetitions, weight);

            Assert.False(result.Success);
            Assert.Equal(expectedMessage, result.Message);
        }

        /// <summary>Si se sube el peso de un ejercicio queda registrado el aumento.</summary>
        [Fact]
        public void UpdateExercise_HigherWeight_RecordsIncrease()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "trainer001", "pass001");
            var routineId = controllers.Routines.AddRoutine(TestWorld.TrainerId, TestWorld.UserId, DateTime.Today, DateTime.Today.AddDays(30)).Id;
            var exerciseId = controllers.Routines.AddExercise(routineId, "Sentadilla", 3, 10, 40).Id;

            controllers.Routines.UpdateExercise(exerciseId, 3, 10, 45);

            var increases = controllers.Routines.GetIncreases(TestWorld.UserId);
            Assert.Single(increases);
            Assert.Equal(5, increases[0].Increase);
        }

        /// <summary>Al borrar un ejercicio se borra de la rutina.</summary>
        [Fact]
        public void DeleteExercise_RemovesIt()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "trainer001", "pass001");
            var routineId = controllers.Routines.AddRoutine(TestWorld.TrainerId, TestWorld.UserId, DateTime.Today, DateTime.Today.AddDays(30)).Id;
            var exerciseId = controllers.Routines.AddExercise(routineId, "Sentadilla", 3, 10, 40).Id;

            var result = controllers.Routines.DeleteExercise(exerciseId);

            Assert.True(result.Success);
            Assert.Empty(controllers.Routines.GetExercises(routineId));
        }
    }
}