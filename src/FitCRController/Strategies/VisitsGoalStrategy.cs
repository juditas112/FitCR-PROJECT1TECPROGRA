using FitCRController.Abstractions;
using FitCRModels;
using FitCRModels.Enums;

namespace FitCRController.Strategies
{
    /// <summary>Estrategia concreta de metas. Meta de visitas: se cumple cuando el usuario llega a la cantidad objetivo de visitas antes de la fecha límite.</summary>
    public class VisitsGoalStrategy : IGoalStrategy
    {
        /// <summary>Tipo de meta que revisa esta estrategia.</summary>
        public GoalType GoalType => GoalType.Visits;

        /// <summary>Nombre que se le muestra al usuario para este tipo de meta.</summary>
        public string DisplayName => "Visitas al gimnasio";

        /// <summary>Nombre de la insignia que da esta estrategia.</summary>
        public string BadgeName => "Meta de visitas cumplida";

        /// <summary>Revisa si la meta se cumplió. Recibe la meta y el servicio de información con las visitas y las mediciones.</summary>
        public bool IsReached(Goal goal, InformationService informationService)
        {
            var visits = informationService.Visits.Count(v => v.UserId == goal.UserId && v.Date.Date <= goal.Deadline.Date);
            return visits >= goal.TargetValue;
        }
    }
}
