using FitCRController.Abstractions;
using FitCRController.Strategies;

namespace FitCRController
{
    /// <summary>Crea todos los controladores compartiendo el mismo servicio de información, para que las vistas reciban un solo objeto. Es el cliente del patrón Strategy: escoge las estrategias concretas y se las entrega a cada contexto.</summary>
    public class ControllerContainer
    {
        /// <summary>Arma los controladores y los conecta con sus estrategias.</summary>
        /// <param name="dataHandler">Forma de cargar y guardar los datos, por ejemplo archivos.</param>
        public ControllerContainer(IDataHandler dataHandler)
        {
            this.InformationService = new InformationService(dataHandler);
            this.Notifications = new NotificationController(this.InformationService, new ITrainerNotificationStrategy[] { new ExpiringRoutineStrategy(), new MeasurementDueStrategy() }, new IUserNotificationStrategy[] { new PaymentDueStrategy() });
            this.Badges = new BadgeController(this.InformationService, this.Notifications, new IShameBadgeStrategy[] { new FewVisitsStrategy(), new NoProgressStrategy(), new MissedGoalStrategy() });
            this.Goals = new GoalController(this.InformationService, this.Badges, new IGoalStrategy[] { new MuscleGoalStrategy(), new FatGoalStrategy(), new VisitsGoalStrategy() });
            this.Login = new LoginController(this.InformationService);
            this.Users = new UserController(this.InformationService, this.Notifications);
            this.Routines = new RoutineController(this.InformationService, this.Notifications);
            this.Visits = new VisitController(this.InformationService, this.Notifications, this.Goals, this.Badges);
            this.Measurements = new MeasurementController(this.InformationService, this.Goals);
            this.Statistics = new StatisticsController(this.InformationService);
            this.GymClasses = new GymClassController(this.InformationService);
            this.Payments = new PaymentController(this.InformationService, this.Notifications);
        }

        /// <summary>Datos que comparten todos los controladores.</summary>
        public InformationService InformationService { get; }

        /// <summary>Controlador del inicio de sesión.</summary>
        public LoginController Login { get; }

        /// <summary>Controlador de los usuarios.</summary>
        public UserController Users { get; }

        /// <summary>Controlador de las rutinas.</summary>
        public RoutineController Routines { get; }

        /// <summary>Controlador de las visitas al gimnasio.</summary>
        public VisitController Visits { get; }

        /// <summary>Controlador de las mediciones corporales.</summary>
        public MeasurementController Measurements { get; }

        /// <summary>Controlador de las metas.</summary>
        public GoalController Goals { get; }

        /// <summary>Controlador de las insignias.</summary>
        public BadgeController Badges { get; }

        /// <summary>Controlador de las notificaciones.</summary>
        public NotificationController Notifications { get; }

        /// <summary>Controlador de las estadísticas.</summary>
        public StatisticsController Statistics { get; }

        /// <summary>Controlador de las clases del gimnasio.</summary>
        public GymClassController GymClasses { get; }

        /// <summary>Controlador de las mensualidades y las facturas.</summary>
        public PaymentController Payments { get; }
    }
}
