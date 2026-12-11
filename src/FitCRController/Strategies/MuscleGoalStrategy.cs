using FitCRController.Abstractions;
using FitCRModels;
using FitCRModels.Enums;

namespace FitCRController.Strategies
{
    /// <summary>Estrategia concreta de metas. Meta de masa muscular: se cumple cuando la última medición tiene al menos el valor objetivo.</summary>
    public class MuscleGoalStrategy : IGoalStrategy
    {
        /// <summary>Tipo de meta que revisa esta estrategia.</summary>
        public GoalType GoalType => GoalType.Muscle;

        /// <summary>Nombre que se le muestra al usuario para este tipo de meta.</summary>
        public string DisplayName => "Musculatura (kg)";

        /// <summary>Nombre de la insignia que da esta estrategia.</summary>
        public string BadgeName => "Meta de musculatura cumplida";

        /// <summary>Revisa si la meta se cumplió. Recibe la meta y el servicio de información con las visitas y las mediciones.</summary>
        public bool IsReached(Goal goal, InformationService informationService)
        {
            var last = informationService.GetLastMeasurement(goal.UserId);
            return last != null && last.MuscleMass >= goal.TargetValue;
        }
    }
}
