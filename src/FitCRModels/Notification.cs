using System.Globalization;

namespace FitCRModels
{
    /// <summary>Representa una notificación de la línea de tiempo de un usuario o de un entrenador.</summary>
    public class Notification
    {
        /// <summary>Crea una notificación a partir de los textos de una línea del archivo.</summary>
        /// <param name="id">Identificador de la notificación.</param>
        /// <param name="recipientId">Identificador de quien la recibe.</param>
        /// <param name="message">Texto del aviso.</param>
        /// <param name="date">Fecha en que se creó.</param>
        public Notification(string id, string recipientId, string message, string date)
        {
            this.Id = id;
            this.RecipientId = recipientId;
            this.Message = message;
            this.Date = DateTime.Parse(date, CultureInfo.InvariantCulture);
        }

        /// <summary>Identificador único de la notificación.</summary>
        public string Id { get; set; }

        /// <summary>Identificador de la persona que recibe el aviso.</summary>
        public string RecipientId { get; set; }

        /// <summary>Texto del aviso.</summary>
        public string Message { get; set; }

        /// <summary>Fecha en que se creó la notificación.</summary>
        public DateTime Date { get; set; }

        /// <summary>Convierte la notificación en la línea que se guarda en el archivo.</summary>
        /// <returns>La línea separada por comas.</returns>
        public override string ToString()
        {
            return string.Join(",", new object[] { this.Id, this.RecipientId, this.Message, this.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        }
    }
}
