using System.Globalization;

namespace FitCRModels
{
    /// <summary>Representa una visita de un usuario al gimnasio.</summary>
    public class Visit
    {
        /// <summary>Crea una visita a partir de los textos de una línea del archivo.</summary>
        /// <param name="id">Identificador de la visita.</param>
        /// <param name="userId">Identificador del usuario que visitó.</param>
        /// <param name="date">Fecha y hora de la visita.</param>
        public Visit(string id, string userId, string date)
        {
            this.Id = id;
            this.UserId = userId;
            this.Date = DateTime.Parse(date, CultureInfo.InvariantCulture);
        }

        /// <summary>Identificador único de la visita.</summary>
        public string Id { get; set; }

        /// <summary>Identificador del usuario que hizo la visita.</summary>
        public string UserId { get; set; }

        /// <summary>Fecha y hora de la visita.</summary>
        public DateTime Date { get; set; }

        /// <summary>Convierte la visita en la línea que se guarda en el archivo.</summary>
        /// <returns>La línea separada por comas.</returns>
        public override string ToString()
        {
            return string.Join(",", new object[] { this.Id, this.UserId, this.Date.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) });
        }
    }
}
