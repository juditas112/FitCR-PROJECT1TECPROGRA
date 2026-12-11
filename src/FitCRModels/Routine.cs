using System.Globalization;

namespace FitCRModels
{
    /// <summary>Representa una rutina que un entrenador le asigna a un usuario.</summary>
    public class Routine
    {
        /// <summary>Crea una rutina a partir de los textos de una línea del archivo.</summary>
        /// <param name="id">Identificador de la rutina.</param>
        /// <param name="userId">Identificador del usuario que la usa.</param>
        /// <param name="trainerId">Identificador del entrenador que la creó.</param>
        /// <param name="startDate">Fecha de inicio.</param>
        /// <param name="endDate">Fecha de vencimiento.</param>
        public Routine(string id, string userId, string trainerId, string startDate, string endDate)
        {
            this.Id = id;
            this.UserId = userId;
            this.TrainerId = trainerId;
            this.StartDate = DateTime.Parse(startDate, CultureInfo.InvariantCulture);
            this.EndDate = DateTime.Parse(endDate, CultureInfo.InvariantCulture);
        }

        /// <summary>Identificador único de la rutina.</summary>
        public string Id { get; set; }

        /// <summary>Identificador del usuario al que se le asignó la rutina.</summary>
        public string UserId { get; set; }

        /// <summary>Identificador del entrenador que creó la rutina.</summary>
        public string TrainerId { get; set; }

        /// <summary>Fecha en que empieza la rutina.</summary>
        public DateTime StartDate { get; set; }

        /// <summary>Fecha en que vence la rutina.</summary>
        public DateTime EndDate { get; set; }

        /// <summary>Indica si la rutina ya venció, es decir, si su fecha final es anterior a hoy.</summary>
        public bool IsExpired
        {
            get
            {
                return this.EndDate.Date < DateTime.Today;
            }
        }

        /// <summary>Convierte la rutina en la línea que se guarda en el archivo.</summary>
        /// <returns>La línea separada por comas.</returns>
        public override string ToString()
        {
            return string.Join(",", new object[] { this.Id, this.UserId, this.TrainerId, this.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), this.EndDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        }
    }
}
