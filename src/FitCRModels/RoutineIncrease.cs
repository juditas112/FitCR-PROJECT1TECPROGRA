using System.Globalization;

namespace FitCRModels
{
    /// <summary>Representa un aumento de peso hecho a un ejercicio de una rutina.</summary>
    public class RoutineIncrease
    {
        /// <summary>Crea un aumento a partir de los textos de una línea del archivo.</summary>
        /// <param name="id">Identificador del aumento.</param>
        /// <param name="routineId">Identificador de la rutina.</param>
        /// <param name="exerciseId">Identificador del ejercicio.</param>
        /// <param name="date">Fecha del aumento.</param>
        /// <param name="previousWeight">Peso que tenía antes.</param>
        /// <param name="newWeight">Peso nuevo.</param>
        public RoutineIncrease(string id, string routineId, string exerciseId, string date, string previousWeight, string newWeight)
        {
            this.Id = id;
            this.RoutineId = routineId;
            this.ExerciseId = exerciseId;
            this.Date = DateTime.Parse(date, CultureInfo.InvariantCulture);
            this.PreviousWeight = double.Parse(previousWeight, CultureInfo.InvariantCulture);
            this.NewWeight = double.Parse(newWeight, CultureInfo.InvariantCulture);
        }

        /// <summary>Identificador único del aumento.</summary>
        public string Id { get; set; }

        /// <summary>Identificador de la rutina a la que pertenece.</summary>
        public string RoutineId { get; set; }

        /// <summary>Identificador del ejercicio que se aumentó.</summary>
        public string ExerciseId { get; set; }

        /// <summary>Fecha en que se hizo el aumento.</summary>
        public DateTime Date { get; set; }

        /// <summary>Peso que tenía el ejercicio antes del aumento.</summary>
        public double PreviousWeight { get; set; }

        /// <summary>Peso que tiene el ejercicio después del aumento.</summary>
        public double NewWeight { get; set; }

        /// <summary>Cantidad de peso que se aumentó (nuevo menos anterior).</summary>
        public double Increase
        {
            get
            {
                return this.NewWeight - this.PreviousWeight;
            }
        }

        /// <summary>Convierte el aumento en la línea que se guarda en el archivo.</summary>
        /// <returns>La línea separada por comas.</returns>
        public override string ToString()
        {
            return string.Join(",", new object[] { this.Id, this.RoutineId, this.ExerciseId, this.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), this.PreviousWeight.ToString(CultureInfo.InvariantCulture), this.NewWeight.ToString(CultureInfo.InvariantCulture) });
        }
    }
}
