using System.Globalization;

namespace FitCRModels
{
    /// <summary>Representa el cobro de la mensualidad de un usuario para un mes.</summary>
    public class Payment
    {
        /// <summary>Crea un cobro a partir de los textos de una línea del archivo.</summary>
        /// <param name="id">Identificador del cobro.</param>
        /// <param name="userId">Identificador del usuario que debe pagar.</param>
        /// <param name="month">Primer día del mes que se cobra.</param>
        /// <param name="amount">Monto de la mensualidad en colones.</param>
        /// <param name="dueDate">Fecha en que vence el pago.</param>
        /// <param name="isPaid">Indica si ya se pagó (true o false).</param>
        /// <param name="paidDate">Fecha en que se pagó, vacía si todavía está pendiente.</param>
        public Payment(string id, string userId, string month, string amount, string dueDate, string isPaid, string paidDate)
        {
            this.Id = id;
            this.UserId = userId;
            this.Month = DateTime.Parse(month, CultureInfo.InvariantCulture);
            this.Amount = double.Parse(amount, CultureInfo.InvariantCulture);
            this.DueDate = DateTime.Parse(dueDate, CultureInfo.InvariantCulture);
            this.IsPaid = bool.Parse(isPaid);
            this.PaidDate = string.IsNullOrWhiteSpace(paidDate) ? null : DateTime.Parse(paidDate, CultureInfo.InvariantCulture);
        }

        /// <summary>Identificador del cobro.</summary>
        public string Id { get; set; }

        /// <summary>Identificador del usuario que debe pagar.</summary>
        public string UserId { get; set; }

        /// <summary>Primer día del mes que se cobra.</summary>
        public DateTime Month { get; set; }

        /// <summary>Monto de la mensualidad en colones.</summary>
        public double Amount { get; set; }

        /// <summary>Fecha en que vence el pago.</summary>
        public DateTime DueDate { get; set; }

        /// <summary>Indica si el cobro ya se pagó.</summary>
        public bool IsPaid { get; set; }

        /// <summary>Fecha en que se pagó, o null si todavía está pendiente.</summary>
        public DateTime? PaidDate { get; set; }

        /// <summary>Convierte el cobro en la línea que se guarda en el archivo.</summary>
        /// <returns>Los datos separados por comas.</returns>
        public override string ToString()
        {
            var paid = this.PaidDate.HasValue ? this.PaidDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : string.Empty;
            return string.Join(",", new object[] { this.Id, this.UserId, this.Month.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), this.Amount.ToString(CultureInfo.InvariantCulture), this.DueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), this.IsPaid, paid });
        }
    }
}
