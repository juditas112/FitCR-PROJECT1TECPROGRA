using System.Globalization;
using FitCRModels;

namespace FitCRController
{
    /// <summary>Controlador de las mensualidades: genera los cobros, registra los pagos y arma las facturas. Generar cobros y registrar pagos solo lo puede hacer un administrador.</summary>
    public class PaymentController : BaseController
    {
        private const int DueDay = 20;
        private const double MaximumAmount = 1000000;

        private static readonly CultureInfo SpanishCulture = new CultureInfo("es-CR");

        private readonly NotificationController notificationController;

        /// <summary>Crea el controlador.</summary>
        /// <param name="informationService">Servicio con los datos de la aplicación.</param>
        /// <param name="notificationController">Se usa para avisarle al usuario cuando se registra su pago.</param>
        public PaymentController(InformationService informationService, NotificationController notificationController)
            : base(informationService)
        {
            this.notificationController = notificationController;
        }

        /// <summary>Da el nombre de un mes en español, por ejemplo "diciembre 2026".</summary>
        /// <param name="month">Cualquier fecha del mes.</param>
        /// <returns>El mes y el año escritos.</returns>
        public static string GetMonthName(DateTime month)
        {
            return month.ToString("MMMM yyyy", SpanishCulture);
        }

        /// <summary>Obtiene los cobros de un usuario, del mes más nuevo al más viejo.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <returns>La lista de cobros.</returns>
        public List<Payment> GetPayments(string userId)
        {
            return this.InformationService.Payments
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.Month)
                .ToList();
        }

        /// <summary>Obtiene los cobros de todos los usuarios, del mes más nuevo al más viejo.</summary>
        /// <param name="onlyPending">Si es true, solo devuelve los que todavía no se pagan.</param>
        /// <returns>La lista de cobros.</returns>
        public List<Payment> GetAllPayments(bool onlyPending)
        {
            return this.InformationService.Payments
                .Where(p => !onlyPending || !p.IsPaid)
                .OrderByDescending(p => p.Month)
                .ThenBy(p => p.UserId)
                .ToList();
        }

        /// <summary>Genera el cobro de un mes para todos los usuarios activos que todavía no lo tienen. El pago vence el día 20 del mes.</summary>
        /// <param name="month">Cualquier fecha del mes que se quiere cobrar.</param>
        /// <param name="amount">Monto de la mensualidad en colones.</param>
        /// <returns>El resultado de la operación, con la cantidad de cobros creados en el mensaje.</returns>
        public OperationResult GenerateCharges(DateTime month, double amount)
        {
            var notAllowed = this.EnsureAdmin();
            if (notAllowed != null)
            {
                return notAllowed;
            }

            if (amount <= 0 || amount > MaximumAmount)
            {
                return OperationResult.Fail($"El monto debe estar entre 1 y {MaximumAmount.ToString("N0", SpanishCulture)} colones.");
            }

            var firstDay = new DateTime(month.Year, month.Month, 1, 0, 0, 0, DateTimeKind.Local);
            var dueDate = new DateTime(month.Year, month.Month, DueDay, 0, 0, 0, DateTimeKind.Local);
            var created = 0;

            foreach (var userId in this.InformationService.Users.Where(u => u.IsActive).Select(u => u.Id))
            {
                if (this.InformationService.Payments.Any(p => p.UserId == userId && p.Month.Year == firstDay.Year && p.Month.Month == firstDay.Month))
                {
                    continue;
                }

                var id = IdGenerator.Next("P", this.InformationService.Payments.Select(p => p.Id), 4);
                this.InformationService.Payments.Add(new Payment(id, userId, CsvFormat.Date(firstDay), CsvFormat.Number(amount), CsvFormat.Date(dueDate), bool.FalseString, string.Empty));
                created++;
            }

            if (created == 0)
            {
                return OperationResult.Fail("Ese mes ya tiene cobro para todos los usuarios activos.");
            }

            this.InformationService.Save(this.InformationService.Payments);
            return OperationResult.Ok($"Se generaron {created} cobros de {GetMonthName(firstDay)}.");
        }

        /// <summary>Registra que un usuario pagó su mensualidad y se lo avisa en su línea de tiempo.</summary>
        /// <param name="paymentId">Identificador del cobro.</param>
        /// <returns>El resultado de la operación.</returns>
        public OperationResult RegisterPayment(string paymentId)
        {
            var notAllowed = this.EnsureAdmin();
            if (notAllowed != null)
            {
                return notAllowed;
            }

            var payment = this.InformationService.Payments.FirstOrDefault(p => p.Id == paymentId);
            if (payment == null)
            {
                return OperationResult.Fail("El cobro no existe.");
            }

            if (payment.IsPaid)
            {
                return OperationResult.Fail("Ese cobro ya estaba pagado.");
            }

            payment.IsPaid = true;
            payment.PaidDate = DateTime.Today;
            this.InformationService.Save(this.InformationService.Payments);
            this.notificationController.Add(payment.UserId, $"Recibimos el pago de tu mensualidad de {GetMonthName(payment.Month)}. Gracias.");
            return OperationResult.Ok("Pago registrado.");
        }

        /// <summary>Arma la factura de un cobro. Solo la puede ver el administrador o el usuario dueño del cobro.</summary>
        /// <param name="paymentId">Identificador del cobro.</param>
        /// <returns>La factura, o null si el cobro no existe o la persona no puede verla.</returns>
        public Invoice? GetInvoice(string paymentId)
        {
            var payment = this.InformationService.Payments.FirstOrDefault(p => p.Id == paymentId);
            var person = this.InformationService.CurrentPerson;
            if (payment == null || person == null || (person.Role != FitCRModels.Enums.Role.Admin && person.Id != payment.UserId))
            {
                return null;
            }

            var user = this.InformationService.Users.FirstOrDefault(u => u.Id == payment.UserId);
            if (user == null)
            {
                return null;
            }

            return new Invoice
            {
                Number = "F-" + payment.Id,
                IssueDate = payment.PaidDate ?? DateTime.Today,
                UserId = user.Id,
                UserName = $"{user.Name} {user.LastName}",
                Email = user.Email,
                Concept = "Mensualidad de " + GetMonthName(payment.Month),
                Amount = payment.Amount,
                DueDate = payment.DueDate,
                IsPaid = payment.IsPaid,
                PaidDate = payment.PaidDate,
            };
        }

        /// <summary>Busca el nombre completo de un usuario.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <returns>El nombre y los apellidos, o el identificador si no existe.</returns>
        public string GetUserName(string userId)
        {
            var user = this.InformationService.Users.FirstOrDefault(u => u.Id == userId);
            return user == null ? userId : $"{user.Name} {user.LastName}";
        }
    }
}
