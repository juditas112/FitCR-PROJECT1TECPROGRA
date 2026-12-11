using System.Globalization;
using FitCRModels.Enums;

namespace FitCRModels
{
    /// <summary>Representa una clase que ofrece el gimnasio.</summary>
    public class GymClass
    {
        /// <summary>Crea una clase a partir de los textos de una línea del archivo.</summary>
        /// <param name="id">Identificador de la clase.</param>
        /// <param name="classType">Tipo de clase como número.</param>
        /// <param name="day">Día de la semana en que se imparte.</param>
        /// <param name="startTime">Hora de inicio.</param>
        /// <param name="endTime">Hora de fin.</param>
        /// <param name="trainerId">Identificador del entrenador que la imparte.</param>
        public GymClass(string id, string classType, string day, string startTime, string endTime, string trainerId)
        {
            this.Id = id;
            this.ClassType = (GymClassType)int.Parse(classType, CultureInfo.InvariantCulture);
            this.Day = day;
            this.StartTime = TimeSpan.Parse(startTime, CultureInfo.InvariantCulture);
            this.EndTime = TimeSpan.Parse(endTime, CultureInfo.InvariantCulture);
            this.TrainerId = trainerId;
        }

        /// <summary>Identificador único de la clase.</summary>
        public string Id { get; set; }

        /// <summary>Tipo de clase, por ejemplo yoga o zumba.</summary>
        public GymClassType ClassType { get; set; }

        /// <summary>Día de la semana en que se imparte.</summary>
        public string Day { get; set; }

        /// <summary>Hora de inicio de la clase.</summary>
        public TimeSpan StartTime { get; set; }

        /// <summary>Hora de fin de la clase.</summary>
        public TimeSpan EndTime { get; set; }

        /// <summary>Identificador del entrenador que imparte la clase.</summary>
        public string TrainerId { get; set; }

        /// <summary>Convierte la clase en la línea que se guarda en el archivo.</summary>
        /// <returns>La línea separada por comas.</returns>
        public override string ToString()
        {
            return string.Join(",", new object[] { this.Id, (int)this.ClassType, this.Day, this.StartTime.ToString(@"hh\:mm", CultureInfo.InvariantCulture), this.EndTime.ToString(@"hh\:mm", CultureInfo.InvariantCulture), this.TrainerId });
        }
    }
}
