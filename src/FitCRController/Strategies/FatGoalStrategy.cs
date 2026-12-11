using FitCRController.Abstractions;
using FitCRModels;
using FitCRModels.Enums;

namespace FitCRController.Strategies
{
    /// <summary>Estrategia concreta de metas. Meta de grasa corporal: se cumple cuando la última medición tiene el valor objetivo o menos.</summary>
    public class FatGoalStrategy : IGoalStrategy
    {
        /// <summary>Tipo de meta que revisa esta estrategia.</summary>
        public GoalType GoalType => GoalType.Fat;

        /// <summary>Nombre que se le muestra al usuario para este tipo de meta.</summary>
        public string DisplayName => "Grasa corporal (%)";

        /// <summary>Nombre de la insignia que da esta estrategia.</summary>
        public string BadgeName => "Meta de grasa cumplida";

        /// <summary>Revisa si la meta se cumplió. Recibe la meta y el servicio de información con las visitas y las mediciones.</summary>
        public bool IsReached(Goal goal, InformationService informationService)
        {
            var last = informationService.GetLastMeasurement(goal.UserId);
            return last != null && last.BodyFat <= goal.TargetValue;
        }
    }
}
