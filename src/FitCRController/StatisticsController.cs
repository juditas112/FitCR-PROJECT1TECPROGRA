using FitCRModels;
using FitCRModels.Enums;

namespace FitCRController
{
    /// <summary>Controlador de las estadísticas, que se calculan cuando el usuario las pide. Solo el usuario básico puede verlas.</summary>
    public class StatisticsController : BaseController
    {
        private const int RankingSize = 10;

        /// <summary>Crea el controlador.</summary>
        /// <param name="informationService">Servicio con los datos de la aplicación.</param>
        public StatisticsController(InformationService informationService)
            : base(informationService)
        {
        }

        /// <summary>Revisa que quien inició sesión pueda ver las estadísticas y que el rango de fechas sea válido.</summary>
        /// <param name="from">Fecha inicial.</param>
        /// <param name="to">Fecha final.</param>
        /// <returns>El resultado de la validación.</returns>
        public OperationResult Validate(DateTime from, DateTime to)
        {
            if (this.InformationService.CurrentPerson?.Role != Role.BasicUser)
            {
                return OperationResult.Fail("Las estadísticas son solo para el usuario básico.");
            }

            return from.Date > to.Date ? OperationResult.Fail("La fecha inicial no puede ser posterior a la fecha final.") : OperationResult.Ok(string.Empty);
        }

        /// <summary>Calcula cómo cambiaron el peso, la grasa y la masa muscular de un usuario en un rango de fechas. Los cambios son cero si hay menos de dos mediciones.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <param name="from">Fecha inicial.</param>
        /// <param name="to">Fecha final.</param>
        /// <returns>El resumen del progreso.</returns>
        public ProgressSummary GetProgress(string userId, DateTime from, DateTime to)
        {
            var summary = new ProgressSummary
            {
                Visits = this.CountVisits(userId, from, to),
                GoalsAchieved = this.InformationService.Goals.Count(g =>
                    g.UserId == userId && g.IsAchieved && g.Deadline.Date >= from.Date && g.Deadline.Date <= to.Date),
            };

            var measurements = this.InformationService.Measurements
                .Where(m => m.UserId == userId && m.Date.Date >= from.Date && m.Date.Date <= to.Date)
                .OrderBy(m => m.Date)
                .ToList();

            if (measurements.Count >= 2)
            {
                var first = measurements[0];
                var last = measurements[^1];
                summary.HasEnoughData = true;
                summary.WeightChange = Math.Round(last.Weight - first.Weight, 2);
                summary.BodyFatChange = Math.Round(last.BodyFat - first.BodyFat, 2);
                summary.MuscleMassChange = Math.Round(last.MuscleMass - first.MuscleMass, 2);
            }

            return summary;
        }

        /// <summary>Obtiene las mediciones de un usuario en un rango de fechas, de la más vieja a la más nueva.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <param name="from">Fecha inicial.</param>
        /// <param name="to">Fecha final.</param>
        /// <returns>La lista de mediciones.</returns>
        public List<Measurement> GetMeasurementsInRange(string userId, DateTime from, DateTime to)
        {
            return this.InformationService.Measurements
                .Where(m => m.UserId == userId && m.Date.Date >= from.Date && m.Date.Date <= to.Date)
                .OrderBy(m => m.Date)
                .ToList();
        }

        /// <summary>Calcula cuántas visitas tuvo un usuario en cada semana de un rango. La llave es el lunes de la semana.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <param name="from">Fecha inicial.</param>
        /// <param name="to">Fecha final.</param>
        /// <returns>Una pareja de lunes y cantidad de visitas por semana.</returns>
        public List<KeyValuePair<DateTime, int>> GetWeeklyVisits(string userId, DateTime from, DateTime to)
        {
            var visits = this.InformationService.Visits
                .Where(v => v.UserId == userId && v.Date.Date >= from.Date && v.Date.Date <= to.Date)
                .ToList();
            var weeks = new List<KeyValuePair<DateTime, int>>();

            for (var start = StartOfWeek(from); start <= to.Date; start = start.AddDays(7))
            {
                var end = start.AddDays(7);
                weeks.Add(new KeyValuePair<DateTime, int>(start, visits.Count(v => v.Date.Date >= start && v.Date.Date < end)));
            }

            return weeks;
        }

        /// <summary>Obtiene los 10 usuarios con más visitas en un rango de fechas.</summary>
        /// <param name="from">Fecha inicial.</param>
        /// <param name="to">Fecha final.</param>
        /// <returns>El ranking de los más constantes.</returns>
        public List<RankingEntry> GetTopVisitors(DateTime from, DateTime to)
        {
            return this.BuildRanking(from, to)
                .OrderByDescending(r => r.Visits)
                .ThenBy(r => r.User.Id)
                .Take(RankingSize)
                .ToList();
        }

        /// <summary>Obtiene los 10 usuarios con menos visitas en un rango de fechas.</summary>
        /// <param name="from">Fecha inicial.</param>
        /// <param name="to">Fecha final.</param>
        /// <returns>El ranking de los más ausentes.</returns>
        public List<RankingEntry> GetTopAbsent(DateTime from, DateTime to)
        {
            return this.BuildRanking(from, to)
                .OrderBy(r => r.Visits)
                .ThenBy(r => r.User.Id)
                .Take(RankingSize)
                .ToList();
        }

        private static DateTime StartOfWeek(DateTime date)
        {
            return date.Date.AddDays(-(((int)date.DayOfWeek + 6) % 7));
        }

        private List<RankingEntry> BuildRanking(DateTime from, DateTime to)
        {
            return this.InformationService.Users
                .Select(u => new RankingEntry(u, this.CountVisits(u.Id, from, to)))
                .ToList();
        }

        private int CountVisits(string userId, DateTime from, DateTime to)
        {
            return this.InformationService.Visits.Count(v => v.UserId == userId && v.Date.Date >= from.Date && v.Date.Date <= to.Date);
        }
    }
}
