using FitCRController.Abstractions;

namespace FitCRController.Strategies
{
    /// <summary>Estrategia concreta de insignias de la vergüenza. Insignia para los usuarios que no tienen ninguna medición en los últimos 45 días.</summary>
    public class NoProgressStrategy : IShameBadgeStrategy
    {
        private const int WindowDays = 45;

        /// <summary>Nombre de la insignia que da esta estrategia.</summary>
        public string BadgeName => "Sin agregar progreso";

        /// <summary>Busca los identificadores de los usuarios que merecen la insignia en este momento.</summary>
        public IEnumerable<string> GetUserIds(InformationService informationService)
        {
            var since = DateTime.Today.AddDays(-WindowDays);
            return informationService.Users
                .Where(u => !informationService.Measurements.Any(m => m.UserId == u.Id && m.Date.Date >= since))
                .Select(u => u.Id)
                .ToList();
        }
    }
}
