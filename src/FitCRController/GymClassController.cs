using FitCRModels;
using FitCRModels.Enums;

namespace FitCRController
{
    /// <summary>Controlador de las clases que ofrece el gimnasio.</summary>
    public class GymClassController : BaseController
    {
        private static readonly string[] DaysOfWeek = { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" };

        private static readonly Dictionary<GymClassType, string> ClassNames = new Dictionary<GymClassType, string>
        {
            { GymClassType.Yoga, "Yoga" },
            { GymClassType.OpenGym, "Hora de gimnasio abierto" },
            { GymClassType.CrossFit, "Crossfit" },
            { GymClassType.Zumba, "Zumba" },
            { GymClassType.Spinning, "Spinning" },
        };

        /// <summary>Crea el controlador.</summary>
        /// <param name="informationService">Servicio con los datos de la aplicación.</param>
        public GymClassController(InformationService informationService)
            : base(informationService)
        {
        }

        /// <summary>Obtiene el nombre que se muestra para un tipo de clase.</summary>
        /// <param name="type">Tipo de clase.</param>
        /// <returns>El nombre para mostrar.</returns>
        public static string GetClassName(GymClassType type)
        {
            return ClassNames.TryGetValue(type, out var name) ? name : type.ToString();
        }

        /// <summary>Obtiene todas las clases, agrupadas por tipo y ordenadas por día y hora.</summary>
        /// <returns>La lista de clases.</returns>
        public List<GymClass> GetClasses()
        {
            return this.InformationService.GymClasses
                .OrderBy(c => c.ClassType)
                .ThenBy(c => Array.IndexOf(DaysOfWeek, c.Day))
                .ThenBy(c => c.StartTime)
                .ToList();
        }

        /// <summary>Obtiene las clases que imparte un entrenador.</summary>
        /// <param name="trainerId">Identificador del entrenador.</param>
        /// <returns>La lista de clases del entrenador.</returns>
        public List<GymClass> GetClassesOfTrainer(string trainerId)
        {
            return this.GetClasses().Where(c => c.TrainerId == trainerId).ToList();
        }
    }
}
