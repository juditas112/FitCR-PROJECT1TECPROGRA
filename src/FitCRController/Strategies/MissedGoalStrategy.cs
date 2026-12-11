using FitCRController.Abstractions;

namespace FitCRController.Strategies
{
    /// <summary>Estrategia concreta de insignias de la vergüenza. Insignia para los usuarios que no cumplieron una meta antes de su fecha límite.</summary>
    public class MissedGoalStrategy : IShameBadgeStrategy
    {
        /// <summary>Nombre de la insignia que da esta estrategia.</summary>
        public string BadgeName => "Objetivo no cumplido";

        /// <summary>Busca los identificadores de los usuarios que merecen la insignia en este momento.</summary>
        public IEnumerable<string> GetUserIds(InformationService informationService)
        {
            return informationService.Goals
                .Where(g => !g.IsAchieved && g.Deadline.Date < DateTime.Today)
                .Select(g => g.UserId)
                .Distinct()
                .ToList();
        }
    }
}
