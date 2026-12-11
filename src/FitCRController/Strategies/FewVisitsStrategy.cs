using FitCRController.Abstractions;

namespace FitCRController.Strategies
{
    /// <summary>Estrategia concreta de insignias de la vergüenza. Insignia para los 10 usuarios con menos visitas en los últimos 30 días.</summary>
    public class FewVisitsStrategy : IShameBadgeStrategy
    {
        private const int WindowDays = 30;
        private const int RankingSize = 10;

        /// <summary>Nombre de la insignia que da esta estrategia.</summary>
        public string BadgeName => "Top 10 con menos visitas";

        /// <summary>Busca los identificadores de los usuarios que merecen la insignia en este momento.</summary>
        public IEnumerable<string> GetUserIds(InformationService informationService)
        {
            var since = DateTime.Today.AddDays(-WindowDays);
            return informationService.Users
                .OrderBy(u => informationService.Visits.Count(v => v.UserId == u.Id && v.Date.Date >= since))
                .ThenBy(u => u.Id)
                .Take(RankingSize)
                .Select(u => u.Id)
                .ToList();
        }
    }
}
