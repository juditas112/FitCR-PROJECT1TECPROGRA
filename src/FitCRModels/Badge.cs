using System.Globalization;
using FitCRModels.Enums;

namespace FitCRModels
{
    /// <summary>Representa una insignia ganada por un usuario. Puede ser un logro o una insignia de la vergüenza.</summary>
    public class Badge
    {
        /// <summary>Crea una insignia a partir de los textos de una línea del archivo.</summary>
        /// <param name="id">Identificador de la insignia.</param>
        /// <param name="userId">Identificador del usuario que la tiene.</param>
        /// <param name="badgeType">Tipo de insignia como número (0 logro, 1 vergüenza).</param>
        /// <param name="name">Nombre de la insignia.</param>
        /// <param name="date">Fecha en que se ganó.</param>
        public Badge(string id, string userId, string badgeType, string name, string date)
        {
            this.Id = id;
            this.UserId = userId;
            this.BadgeType = (BadgeType)int.Parse(badgeType, CultureInfo.InvariantCulture);
            this.Name = name;
            this.Date = DateTime.Parse(date, CultureInfo.InvariantCulture);
        }

        /// <summary>Identificador único de la insignia.</summary>
        public string Id { get; set; }

        /// <summary>Identificador del usuario dueño de la insignia.</summary>
        public string UserId { get; set; }

        /// <summary>Indica si es un logro o una insignia de la vergüenza.</summary>
        public BadgeType BadgeType { get; set; }

        /// <summary>Nombre que se muestra al usuario.</summary>
        public string Name { get; set; }

        /// <summary>Fecha en que se ganó la insignia.</summary>
        public DateTime Date { get; set; }

        /// <summary>Convierte la insignia en la línea que se guarda en el archivo.</summary>
        /// <returns>La línea separada por comas.</returns>
        public override string ToString()
        {
            return string.Join(",", new object[] { this.Id, this.UserId, (int)this.BadgeType, this.Name, this.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        }
    }
}
