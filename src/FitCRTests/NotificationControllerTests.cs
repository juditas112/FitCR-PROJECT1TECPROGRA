using FitCRModels;
using FitCRTests.Helpers;

namespace FitCRTests
{
    /// <summary>prueba de notificaciones.</summary>
    public class NotificationControllerTests
    {
        /// <summary>una notificación agregada se puede leer después.</summary>
        [Fact]
        public void Add_SavesNotification()
        {
            var controllers = TestWorld.Create();

            controllers.Notifications.Add(TestWorld.UserId, "buenas");

            Assert.Single(controllers.Notifications.GetNotifications(TestWorld.UserId));
        }

        /// <summary>las comas del mensaje se cambian por un punto y coma para no romper el CSV.</summary>
        [Fact]
        public void Add_MessageWithComma_ReplacesComma()
        {
            var controllers = TestWorld.Create();

            controllers.Notifications.Add(TestWorld.UserId, "uno, dos");

            Assert.Equal("uno; dos", controllers.Notifications.GetNotifications(TestWorld.UserId)[0].Message);
        }

        /// <summary>un cobro que vence en 3 dias genera un recordatorio para el usuario.</summary>
        [Fact]
        public void GenerateUserNotifications_PaymentDueSoon_CreatesReminder()
        {
            var controllers = TestWorld.Create();
            AddPayment(controllers, DateTime.Today.AddDays(3), "False");

            var created = controllers.Notifications.GenerateUserNotifications(TestWorld.UserId);

            Assert.Equal(1, created);
        }


        /// <summary>un cobro ya pagado no genera recordatorios.</summary>
        [Fact]
        public void GenerateUserNotifications_PaidPayment_CreatesNothing()
        {
            var controllers = TestWorld.Create();
            AddPayment(controllers, DateTime.Today.AddDays(3), "True");

            var created = controllers.Notifications.GenerateUserNotifications(TestWorld.UserId);

            Assert.Equal(0, created);
        }

        /// <summary>si los usuarios no tienen mediciones, el entrenador asignasdo recibe un aviso para cada uno.</summary>
        [Fact]
        public void GenerateTrainerNotifications_NoMeasurements_NotifiesPerUser()
        {
            var controllers = TestWorld.Create();

            var created = controllers.Notifications.GenerateTrainerNotifications(TestWorld.TrainerId);

            Assert.Equal(2, created);
        }

        /// <summary>una rutina que venza pronto genera un aviso para el entrenador.</summary>
        [Fact]
        public void GenerateTrainerNotifications_ExpiringRoutine_NotifiesTrainer()
        {
            var controllers = TestWorld.Create();
            var start = DateTime.Today.AddDays(-20).ToString("yyyy-MM-dd");
            var end = DateTime.Today.AddDays(3).ToString("yyyy-MM-dd");
            controllers.InformationService.Routines.Add(new Routine("R001", TestWorld.UserId, TestWorld.TrainerId, start, end));

            controllers.Notifications.GenerateTrainerNotifications(TestWorld.TrainerId);

            Assert.Contains(controllers.Notifications.GetNotifications(TestWorld.TrainerId), n => n.Message.StartsWith("La rutina de Natalia Araya vence"));
        }

        /// <summary>agrega un cobro de prueba al usuario con la fecha de vencimiento indicada.</summary>
        private static void AddPayment(FitCRController.ControllerContainer controllers, DateTime dueDate, string isPaid)
        {
            var due = dueDate.ToString("yyyy-MM-dd");
            controllers.InformationService.Payments.Add(new Payment("P0001", TestWorld.UserId, "2026-12-01", "25000", due, isPaid, string.Empty));
        }
    }
}