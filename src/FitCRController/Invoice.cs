namespace FitCRController
{
    /// <summary>Datos de una factura simple de una mensualidad, listos para mostrarse en pantalla.</summary>
    public class Invoice
    {
        /// <summary>Número de la factura.</summary>
        public string Number { get; set; } = string.Empty;

        /// <summary>Fecha en que se emite la factura.</summary>
        public DateTime IssueDate { get; set; }

        /// <summary>Identificador del usuario al que se le factura.</summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>Nombre completo del usuario.</summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>Correo del usuario.</summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>Detalle de lo que se cobra, por ejemplo "Mensualidad de diciembre 2026".</summary>
        public string Concept { get; set; } = string.Empty;

        /// <summary>Monto en colones.</summary>
        public double Amount { get; set; }

        /// <summary>Fecha en que vence el pago.</summary>
        public DateTime DueDate { get; set; }

        /// <summary>Indica si la factura ya está pagada.</summary>
        public bool IsPaid { get; set; }

        /// <summary>Fecha en que se pagó, o null si sigue pendiente.</summary>
        public DateTime? PaidDate { get; set; }
    }
}
