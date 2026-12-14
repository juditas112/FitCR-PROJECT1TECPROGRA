using FitCRTests.Helpers;

namespace FitCRTests
{
    /// <summary>pruebas de mensualidades, pagos y facturas.</summary>
    public class PaymentControllerTests
    {
        /// <summary>el admin genera el cobro del mes para todos los usuarios activos al mismo tiempo.</summary>
        [Fact]
        public void GenerateCharges_AsAdmin_CreatesOnePerActiveUser()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "admin", "admin123");

            var result = controllers.Payments.GenerateCharges(new DateTime(2026, 12, 1), 25000);

            Assert.True(result.Success);
            Assert.Equal(2, controllers.Payments.GetAllPayments(false).Count);
        }

        /// <summary>un usuario deshabilitado no recibe ningun tipo de cobro.</summary>
        [Fact]
        public void GenerateCharges_InactiveUser_IsSkipped()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "admin", "admin123");
            controllers.Users.SetActive(TestWorld.OtherUserId, false);

            controllers.Payments.GenerateCharges(new DateTime(2026, 12, 1), 25000);

            Assert.Single(controllers.Payments.GetAllPayments(false));
        }

        /// <summary>Si ya se genero el cobro del mes, no se va a duplciar el mismo cobro en el mismo mes.</summary>
        [Fact]
        public void GenerateCharges_SameMonthTwice_ReturnsError()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "admin", "admin123");
            controllers.Payments.GenerateCharges(new DateTime(2026, 12, 1), 25000);

            var result = controllers.Payments.GenerateCharges(new DateTime(2026, 12, 1), 25000);

            Assert.False(result.Success);
            Assert.Equal("ese mes ya tiene cobro para todos los usuarios activos.", result.Message, ignoreCase: true);
        }

        /// <summary>solo el admin puede generar cobros.</summary>
        [Fact]
        public void GenerateCharges_NotAdmin_ReturnsError()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "user001", "pass001");

            var result = controllers.Payments.GenerateCharges(new DateTime(2026, 12, 1), 25000);

            Assert.False(result.Success);
            Assert.Equal("solo un administrador puede hacer esta operación.", result.Message, ignoreCase: true);
        }

        /// <summary>rl cobro tiene que ser mayor que cero.</summary>
        [Fact]
        public void GenerateCharges_ZeroAmount_ReturnsError()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "admin", "admin123");

            var result = controllers.Payments.GenerateCharges(new DateTime(2026, 12, 1), 0);

            Assert.False(result.Success);
        }

        /// <summary>al registrarse el pago de un usuario queda pagado y se le notifica al usuario.</summary>
        [Fact]
        public void RegisterPayment_MarksPaidAndNotifies()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "admin", "admin123");
            controllers.Payments.GenerateCharges(new DateTime(2026, 12, 1), 25000);

            var result = controllers.Payments.RegisterPayment("P0001");

            Assert.True(result.Success);
            Assert.True(controllers.Payments.GetPayments(TestWorld.UserId)[0].IsPaid);
            Assert.Contains(controllers.Notifications.GetNotifications(TestWorld.UserId), n => n.Message.StartsWith("Recibimos el pago"));
        }

        /// <summary>un cobro ya pagado no se puede pagar otra vez.</summary>
        [Fact]
        public void RegisterPayment_AlreadyPaid_ReturnsError()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "admin", "admin123");
            controllers.Payments.GenerateCharges(new DateTime(2026, 12, 1), 25000);
            controllers.Payments.RegisterPayment("P0001");

            var result = controllers.Payments.RegisterPayment("P0001");

            Assert.False(result.Success);
            Assert.Equal("ese cobro ya estaba pagado.", result.Message, ignoreCase: true);
        }


        /// <summary>la categoria de pendientes no muestra los cobros ya pagados.</summary>
        [Fact]
        public void GetAllPayments_OnlyPending_HidesPaid()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "admin", "admin123");
            controllers.Payments.GenerateCharges(new DateTime(2026, 12, 1), 25000);
            controllers.Payments.RegisterPayment("P0001");

            var pending = controllers.Payments.GetAllPayments(true);

            Assert.Single(pending);
        }

        /// <summary>el dueño y el admin puede ver la factura.</summary>
        [Fact]
        public void GetInvoice_Owner_ReturnsInvoice()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "admin", "admin123");
            controllers.Payments.GenerateCharges(new DateTime(2026, 12, 1), 25000);
            TestWorld.LoginAs(controllers, "user001", "pass001");

            var invoice = controllers.Payments.GetInvoice("P0001");

            Assert.NotNull(invoice);
            Assert.Equal("F-P0001", invoice!.Number);
            Assert.Equal(25000, invoice.Amount);
        }

        /// <summary>otro usuario no puede ver la factura de alguien más.</summary>
        [Fact]
        public void GetInvoice_OtherUser_ReturnsNull()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "admin", "admin123");
            controllers.Payments.GenerateCharges(new DateTime(2026, 12, 1), 25000);
            TestWorld.LoginAs(controllers, "user002", "pass002");

            var invoice = controllers.Payments.GetInvoice("P0001");

            Assert.Null(invoice);
        }

        /// <summary>e admin puede ver cualquier factura.</summary>
        [Fact]
        public void GetInvoice_Admin_ReturnsInvoice()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "admin", "admin123");
            controllers.Payments.GenerateCharges(new DateTime(2026, 12, 1), 25000);

            var invoice = controllers.Payments.GetInvoice("P0001");

            Assert.NotNull(invoice);
        }

    }
}