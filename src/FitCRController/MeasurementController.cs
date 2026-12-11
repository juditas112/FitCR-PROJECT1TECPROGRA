using FitCRModels;

namespace FitCRController
{
    /// <summary>Controlador de las mediciones corporales de los usuarios.</summary>
    public class MeasurementController : BaseController
    {
        private readonly GoalController goalController;

        /// <summary>Crea el controlador.</summary>
        /// <param name="informationService">Servicio con los datos de la aplicación.</param>
        /// <param name="goalController">Se usa para revisar las metas cuando hay una medición nueva.</param>
        public MeasurementController(InformationService informationService, GoalController goalController)
            : base(informationService)
        {
            this.goalController = goalController;
        }

        /// <summary>Obtiene las mediciones de un usuario, de la más nueva a la más vieja.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <returns>La lista de mediciones.</returns>
        public List<Measurement> GetMeasurements(string userId)
        {
            return this.InformationService.Measurements
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.Date)
                .ToList();
        }

        /// <summary>Agrega una medición. Si es la más nueva se actualiza el peso del usuario y después se revisan sus metas. Solo un entrenador puede hacerlo.</summary>
        /// <param name="userId">Identificador del usuario medido.</param>
        /// <param name="date">Fecha de la medición.</param>
        /// <param name="weight">Peso en kilogramos.</param>
        /// <param name="bodyFat">Porcentaje de grasa corporal.</param>
        /// <param name="muscleMass">Masa muscular en kilogramos.</param>
        /// <returns>El resultado de la operación con el identificador creado.</returns>
        public OperationResult AddMeasurement(string userId, DateTime date, double weight, double bodyFat, double muscleMass)
        {
            var notAllowed = this.EnsureTrainer();
            if (notAllowed != null)
            {
                return notAllowed;
            }

            var user = this.InformationService.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return OperationResult.Fail("The user does not exist.");
            }

            var error = Validate(date, weight, bodyFat, muscleMass);
            if (error != null)
            {
                return OperationResult.Fail(error);
            }

            var isNewest = !this.InformationService.Measurements.Any(m => m.UserId == userId && m.Date.Date > date.Date);
            var id = IdGenerator.Next("M", this.InformationService.Measurements.Select(m => m.Id), 4);

            this.InformationService.Measurements.Add(new Measurement(id, userId, CsvFormat.Date(date), CsvFormat.Number(weight), CsvFormat.Number(bodyFat), CsvFormat.Number(muscleMass)));
            this.InformationService.Save(this.InformationService.Measurements);

            if (isNewest)
            {
                user.Weight = weight;
                this.InformationService.Save(this.InformationService.Users);
            }

            this.goalController.EvaluateGoals(userId);
            return OperationResult.Ok("Measurement added.", id);
        }

        private static string? Validate(DateTime date, double weight, double bodyFat, double muscleMass)
        {
            if (date.Date > DateTime.Today)
            {
                return "The date of the measurement cannot be in the future.";
            }

            var weightError = Validation.WeightError(weight);
            if (weightError != null)
            {
                return weightError;
            }

            if (bodyFat < 2 || bodyFat > 70)
            {
                return "The body fat must be between 2% and 70%.";
            }

            return muscleMass < 5 || muscleMass > 100 ? "The muscle mass must be between 5 and 100 kg." : null;
        }
    }
}
