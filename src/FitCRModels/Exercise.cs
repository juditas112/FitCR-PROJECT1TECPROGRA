using System.Globalization;

namespace FitCRModels
{
    /// <summary>Representa un ejercicio que pertenece a una rutina.</summary>
    public class Exercise
    {
        /// <summary>Crea un ejercicio a partir de los textos de una línea del archivo.</summary>
        /// <param name="id">Identificador del ejercicio.</param>
        /// <param name="routineId">Identificador de la rutina a la que pertenece.</param>
        /// <param name="name">Nombre del ejercicio.</param>
        /// <param name="sets">Cantidad de series.</param>
        /// <param name="repetitions">Repeticiones por serie.</param>
        /// <param name="weight">Peso en kilogramos.</param>
        public Exercise(string id, string routineId, string name, string sets, string repetitions, string weight)
        {
            this.Id = id;
            this.RoutineId = routineId;
            this.Name = name;
            this.Sets = int.Parse(sets, CultureInfo.InvariantCulture);
            this.Repetitions = int.Parse(repetitions, CultureInfo.InvariantCulture);
            this.Weight = double.Parse(weight, CultureInfo.InvariantCulture);
        }

        /// <summary>Identificador único del ejercicio.</summary>
        public string Id { get; set; }

        /// <summary>Identificador de la rutina a la que pertenece el ejercicio.</summary>
        public string RoutineId { get; set; }

        /// <summary>Nombre del ejercicio.</summary>
        public string Name { get; set; }

        /// <summary>Cantidad de series.</summary>
        public int Sets { get; set; }

        /// <summary>Repeticiones por cada serie.</summary>
        public int Repetitions { get; set; }

        /// <summary>Peso que se usa en el ejercicio, en kilogramos.</summary>
        public double Weight { get; set; }

        /// <summary>Convierte el ejercicio en la línea que se guarda en el archivo.</summary>
        /// <returns>La línea separada por comas.</returns>
        public override string ToString()
        {
            return string.Join(",", new object[] { this.Id, this.RoutineId, this.Name, this.Sets, this.Repetitions, this.Weight.ToString(CultureInfo.InvariantCulture) });
        }
    }
}
