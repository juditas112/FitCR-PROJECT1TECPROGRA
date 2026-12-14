using FitCRTests.Helpers;

namespace FitCRTests
{
    /// <summary>mediciones corporales.</summary>
    public class MeasurementControllerTests
    {
        /// <summary>una medición válida se guarda y actualiza el peso del usuario.</summary>
        [Fact]
        public void AddMeasurement_ValidData_SavesAndUpdatesWeight()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "trainer001", "pass001");

            var result = controllers.Measurements.AddMeasurement(TestWorld.UserId, DateTime.Today, 78.5, 20, 35);

            Assert.True(result.Success);
            Assert.Equal(78.5, controllers.Users.GetUser(TestWorld.UserId)!.Weight);
        }


        /// <summary>Un usuario no puede agregar mediciones solo el entrenador asignado.</summary>
        [Fact]
        public void AddMeasurement_NotTrainer_ReturnsError()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "user001", "pass001");

            var result = controllers.Measurements.AddMeasurement(TestWorld.UserId, DateTime.Today, 78.5, 20, 35);

            Assert.False(result.Success);
            Assert.Equal("solo un entrenador puede hacer esta operación.", result.Message, ignoreCase: true);
        }

        /// <summary>La fecha de la medición tiene que ser actual.</summary>
        [Fact]
        public void AddMeasurement_FutureDate_ReturnsError()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "trainer001", "pass001");

            var result = controllers.Measurements.AddMeasurement(TestWorld.UserId, DateTime.Today.AddDays(2), 78.5, 20, 35);

            Assert.False(result.Success);
            Assert.Equal("La fecha de la medición no puede ser futura.", result.Message);
        }

        /// <summary>los valores fuera de rango se rechazan.</summary>
        [Theory]
        [InlineData(10, 20, 35, "El peso debe estar entre 20 y 300 kg.")]
        [InlineData(78, 1, 35, "La grasa corporal debe estar entre 2% y 70%.")]
        [InlineData(78, 20, 2, "La masa muscular debe estar entre 5 y 100 kg.")]
        public void AddMeasurement_OutOfRange_ReturnsError(double weight, double bodyFat, double muscleMass, string expectedMessage)
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "trainer001", "pass001");

            var result = controllers.Measurements.AddMeasurement(TestWorld.UserId, DateTime.Today, weight, bodyFat, muscleMass);

            Assert.False(result.Success);
            Assert.Equal(expectedMessage, result.Message);
        }

        /// <summary>las mediciones salen de la más reciente a la mas antigua.</summary>
        [Fact]
        public void GetMeasurements_ReturnsNewestFirst()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "trainer001", "pass001");
            controllers.Measurements.AddMeasurement(TestWorld.UserId, DateTime.Today.AddDays(-20), 80, 22, 34);
            controllers.Measurements.AddMeasurement(TestWorld.UserId, DateTime.Today, 78, 20, 35);

            var list = controllers.Measurements.GetMeasurements(TestWorld.UserId);

            Assert.Equal(78, list[0].Weight);
        }
    }
}