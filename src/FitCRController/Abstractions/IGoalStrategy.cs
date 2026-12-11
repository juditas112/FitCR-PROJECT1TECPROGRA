using FitCRModels;
using FitCRModels.Enums;

namespace FitCRController.Abstractions
{
    /// <summary>Interfaz del patrón Strategy para las metas. Cada tipo de meta (músculo, grasa, visitas) la implementa con su propia forma de saber si la meta se cumplió. GoalController es el contexto y solo habla con esta interfaz, así que un tipo de meta nuevo solo necesita una clase nueva.</summary>
    public interface IGoalStrategy
    {
        /// <summary>Tipo de meta que esta estrategia sabe revisar.</summary>
        public GoalType GoalType { get; }

        /// <summary>Nombre que se le muestra al usuario en la lista de tipos de meta.</summary>
        public string DisplayName { get; }

        /// <summary>Nombre de la insignia de logro que se da cuando se cumple la meta.</summary>
        public string BadgeName { get; }

        /// <summary>Revisa si la meta se cumplió.</summary>
        /// <param name="goal">Meta que se quiere revisar.</param>
        /// <param name="informationService">Servicio con las visitas y las mediciones del usuario.</param>
        /// <returns>True si la meta se cumplió.</returns>
        public bool IsReached(Goal goal, InformationService informationService);
    }
}
