using System.Globalization;

namespace FitCRModels
{
    /// <summary>Representa una medición corporal de un usuario.</summary>
    public class Measurement
    {
        /// <summary>Crea una medición a partir de los textos de una línea del archivo.</summary>
        /// <param name="id">Identificador de la medición.</param>
        /// <param name="userId">Identificador del usuario medido.</param>
        /// <param name="date">Fecha de la medición.</param>
        /// <param name="weight">Peso en kilogramos.</param>
        /// <param name="bodyFat">Porcentaje de grasa corporal.</param>
        /// <param name="muscleMass">Masa muscular en kilogramos.</param>
        public Measurement(string id, string userId, string date, string weight, string bodyFat, string muscleMass)
        {
            this.Id = id;
            this.UserId = userId;
            this.Date = DateTime.Parse(date, CultureInfo.InvariantCulture);
            this.Weight = double.Parse(weight, CultureInfo.InvariantCulture);
            this.BodyFat = double.Parse(bodyFat, CultureInfo.InvariantCulture);
            this.MuscleMass = double.Parse(muscleMass, CultureInfo.InvariantCulture);
        }

        /// <summary>Identificador único de la medición.</summary>
        public string Id { get; set; }

        /// <summary>Identificador del usuario al que se le tomó la medición.</summary>
        public string UserId { get; set; }

        /// <summary>Fecha en que se tomó la medición.</summary>
        public DateTime Date { get; set; }

        /// <summary>Peso del usuario en kilogramos.</summary>
        public double Weight { get; set; }

        /// <summary>Porcentaje de grasa corporal.</summary>
        public double BodyFat { get; set; }

        /// <summary>Masa muscular en kilogramos.</summary>
        public double MuscleMass { get; set; }

        /// <summary>Convierte la medición en la línea que se guarda en el archivo.</summary>
        /// <returns>La línea separada por comas.</returns>
        public override string ToString()
        {
            return string.Join(",", new object[] { this.Id, this.UserId, this.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), this.Weight.ToString(CultureInfo.InvariantCulture), this.BodyFat.ToString(CultureInfo.InvariantCulture), this.MuscleMass.ToString(CultureInfo.InvariantCulture) });
        }
    }
}
