using FitCRModels;
using FitCRTests.Helpers;

namespace FitCRTests
{
    /// <summary>estadisticas del usuario.</summary>
    public class StatisticsControllerTests
    {
        /// <summary>con dos mediciones en el rango se calculan los cambios entre la primera y la ultima, y se cuentan las visitas del rango.</summary>
        [Fact]
        public void GetProgress_TwoMeasurements_CalculatesChanges()
        {
            var controllers = TestWorld.Create();
            controllers.InformationService.Measurements.Add(new Measurement("M0001", TestWorld.UserId, "2026-11-03", "80", "25", "30"));
            controllers.InformationService.Measurements.Add(new Measurement("M0002", TestWorld.UserId, "2026-11-12", "78", "22", "32"));
            controllers.InformationService.Visits.Add(new Visit("V0001", TestWorld.UserId, "2026-11-05 10:00"));

            var summary = controllers.Statistics.GetProgress(TestWorld.UserId, new DateTime(2026, 11, 2), new DateTime(2026, 11, 15));

            Assert.True(summary.HasEnoughData);
            Assert.Equal(-2, summary.WeightChange);
            Assert.Equal(-3, summary.BodyFatChange);
            Assert.Equal(2, summary.MuscleMassChange);
            Assert.Equal(1, summary.Visits);
        }
    }
}