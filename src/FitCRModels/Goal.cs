using System.Globalization;
using FitCRModels.Enums;

namespace FitCRModels
{
    /// <summary>Representa una meta que se pone un usuario.</summary>
    public class Goal
    {
        /// <summary>Crea una meta a partir de los textos de una línea del archivo.</summary>
        /// <param name="id">Identificador de la meta.</param>
        /// <param name="userId">Identificador del usuario dueño de la meta.</param>
        /// <param name="goalType">Tipo de meta como número (0 músculo, 1 grasa, 2 visitas).</param>
        /// <param name="targetValue">Valor que se quiere alcanzar.</param>
        /// <param name="deadline">Fecha límite.</param>
        /// <param name="isAchieved">Indica si ya se cumplió (true o false).</param>
        public Goal(string id, string userId, string goalType, string targetValue, string deadline, string isAchieved)
        {
            this.Id = id;
            this.UserId = userId;
            this.GoalType = (GoalType)int.Parse(goalType, CultureInfo.InvariantCulture);
            this.TargetValue = double.Parse(targetValue, CultureInfo.InvariantCulture);
            this.Deadline = DateTime.Parse(deadline, CultureInfo.InvariantCulture);
            this.IsAchieved = bool.Parse(isAchieved);
        }

        /// <summary>Identificador único de la meta.</summary>
        public string Id { get; set; }

        /// <summary>Identificador del usuario dueño de la meta.</summary>
        public string UserId { get; set; }

        /// <summary>Tipo de meta: músculo, grasa o visitas.</summary>
        public GoalType GoalType { get; set; }

        /// <summary>Valor que el usuario quiere alcanzar.</summary>
        public double TargetValue { get; set; }

        /// <summary>Fecha límite para cumplir la meta.</summary>
        public DateTime Deadline { get; set; }

        /// <summary>Indica si la meta ya se cumplió.</summary>
        public bool IsAchieved { get; set; }

        /// <summary>Convierte la meta en la línea que se guarda en el archivo.</summary>
        /// <returns>La línea separada por comas.</returns>
        public override string ToString()
        {
            return string.Join(",", new object[] { this.Id, this.UserId, (int)this.GoalType, this.TargetValue.ToString(CultureInfo.InvariantCulture), this.Deadline.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), this.IsAchieved });
        }
    }
}
