using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>Servicio que maneja la información de la aplicación. Carga los archivos una sola vez y comparte las listas con los controladores.</summary>
    public class InformationService
    {
        /// <summary>Carga todas las listas con el manejador de datos recibido.</summary>
        /// <param name="dataHandler">Forma de cargar y guardar los datos, por ejemplo archivos.</param>
        public InformationService(IDataHandler dataHandler)
        {
            this.DataHandler = dataHandler;
            this.Users = this.Load<BasicUser>();
            this.Trainers = this.Load<Trainer>();
            this.Administrators = this.Load<Administrator>();
            this.Payments = this.Load<Payment>();
            this.GymClasses = this.Load<GymClass>();
            this.Routines = this.Load<Routine>();
            this.Exercises = this.Load<Exercise>();
            this.RoutineIncreases = this.Load<RoutineIncrease>();
            this.Visits = this.Load<Visit>();
            this.Measurements = this.Load<Measurement>();
            this.Goals = this.Load<Goal>();
            this.Badges = this.Load<Badge>();
            this.Notifications = this.Load<Notification>();
        }

        /// <summary>Persona que tiene la sesión iniciada, o null si no hay nadie.</summary>
        public Person? CurrentPerson { get; set; }

        /// <summary>Manejador que carga y guarda los datos.</summary>
        public IDataHandler DataHandler { get; set; }

        /// <summary>Errores encontrados al cargar los archivos, por ejemplo líneas dañadas.</summary>
        public List<string> LoadErrors { get; } = new List<string>();

        /// <summary>Lista de usuarios.</summary>
        public List<BasicUser> Users { get; set; }

        /// <summary>Lista de administradores.</summary>
        public List<Administrator> Administrators { get; set; }

        /// <summary>Lista de cobros de mensualidades.</summary>
        public List<Payment> Payments { get; set; }

        /// <summary>Lista de entrenadores.</summary>
        public List<Trainer> Trainers { get; set; }

        /// <summary>Lista de clases del gimnasio.</summary>
        public List<GymClass> GymClasses { get; set; }

        /// <summary>Lista de rutinas.</summary>
        public List<Routine> Routines { get; set; }

        /// <summary>Lista de ejercicios.</summary>
        public List<Exercise> Exercises { get; set; }

        /// <summary>Lista de aumentos de peso de los ejercicios.</summary>
        public List<RoutineIncrease> RoutineIncreases { get; set; }

        /// <summary>Lista de visitas al gimnasio.</summary>
        public List<Visit> Visits { get; set; }

        /// <summary>Lista de mediciones corporales.</summary>
        public List<Measurement> Measurements { get; set; }

        /// <summary>Lista de metas.</summary>
        public List<Goal> Goals { get; set; }

        /// <summary>Lista de insignias.</summary>
        public List<Badge> Badges { get; set; }

        /// <summary>Lista de notificaciones.</summary>
        public List<Notification> Notifications { get; set; }

        /// <summary>Guarda una lista en su archivo.</summary>
        /// <param name="data">Lista a guardar.</param>
        /// <returns>True si se pudo guardar.</returns>
        public bool Save<T>(List<T> data)
        {
            return this.DataHandler.SaveData(Configuration.GetFilePath<T>(), data);
        }

        /// <summary>Obtiene la medición más nueva de un usuario.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <returns>La medición, o null si el usuario no tiene.</returns>
        public Measurement? GetLastMeasurement(string userId)
        {
            return this.Measurements
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.Date)
                .FirstOrDefault();
        }

        private List<T> Load<T>()
        {
            var data = this.DataHandler.LoadData<T>(Configuration.GetFilePath<T>());
            this.LoadErrors.AddRange(this.DataHandler.Errors);
            return data;
        }
    }
}
