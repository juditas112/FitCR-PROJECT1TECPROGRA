using FitCRModels;

namespace FitCRController
{
    /// <summary>Controlador de las rutinas, sus ejercicios y los aumentos de peso que se les hacen.</summary>
    public class RoutineController : BaseController
    {
        private readonly NotificationController notificationController;

        /// <summary>Crea el controlador de rutinas.</summary>
        /// <param name="informationService">Servicio con los datos de la aplicación.</param>
        /// <param name="notificationController">Se usa para avisarle al usuario cuando le cambian la rutina.</param>
        public RoutineController(InformationService informationService, NotificationController notificationController)
            : base(informationService)
        {
            this.notificationController = notificationController;
        }

        /// <summary>Obtiene las rutinas de un usuario, de la más nueva a la más vieja.</summary>
        public List<Routine> GetRoutines(string userId)
        {
            return this.InformationService.Routines
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.StartDate)
                .ToList();
        }

        /// <summary>Obtiene las últimas rutinas de un usuario.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <param name="count">Cantidad de rutinas que se quieren, 5 por defecto.</param>
        /// <returns>Las rutinas más recientes.</returns>
        public List<Routine> GetLastRoutines(string userId, int count = 5)
        {
            return this.GetRoutines(userId).Take(count).ToList();
        }

        /// <summary>Obtiene los ejercicios de una rutina.</summary>
        /// <param name="routineId">Identificador de la rutina.</param>
        /// <returns>La lista de ejercicios.</returns>
        public List<Exercise> GetExercises(string routineId)
        {
            return this.InformationService.Exercises.Where(e => e.RoutineId == routineId).ToList();
        }

        /// <summary>Obtiene el nombre de un ejercicio. Si no existe, devuelve el identificador.</summary>
        /// <param name="exerciseId">Identificador del ejercicio.</param>
        /// <returns>El nombre del ejercicio.</returns>
        public string GetExerciseName(string exerciseId)
        {
            return this.InformationService.Exercises.FirstOrDefault(e => e.Id == exerciseId)?.Name ?? exerciseId;
        }

        /// <summary>Obtiene todos los aumentos hechos en las rutinas de un usuario, del más nuevo al más viejo.</summary>
        public List<RoutineIncrease> GetIncreases(string userId)
        {
            var routineIds = this.InformationService.Routines.Where(r => r.UserId == userId).Select(r => r.Id).ToHashSet();
            return this.InformationService.RoutineIncreases
                .Where(i => routineIds.Contains(i.RoutineId))
                .OrderByDescending(i => i.Date)
                .ToList();
        }

        /// <summary>Agrega una rutina para un usuario. Si sale bien, el identificador de la rutina nueva viene en el resultado.</summary>
        public OperationResult AddRoutine(string trainerId, string userId, DateTime startDate, DateTime endDate)
        {
            var notAllowed = this.EnsureTrainer();
            if (notAllowed != null)
            {
                return notAllowed;
            }

            if (!this.InformationService.Trainers.Any(t => t.Id == trainerId))
            {
                return OperationResult.Fail("El entrenador no existe.");
            }

            if (!this.InformationService.Users.Any(u => u.Id == userId))
            {
                return OperationResult.Fail("El usuario no existe.");
            }

            if (endDate.Date < startDate.Date)
            {
                return OperationResult.Fail("La fecha final no puede ser anterior a la fecha de inicio.");
            }

            var id = IdGenerator.Next("R", this.InformationService.Routines.Select(r => r.Id), 3);
            this.InformationService.Routines.Add(new Routine(id, userId, trainerId, CsvFormat.Date(startDate), CsvFormat.Date(endDate)));
            this.InformationService.Save(this.InformationService.Routines);
            this.notificationController.Add(userId, "Nueva rutina agregada");
            return OperationResult.Ok("Rutina agregada.", id);
        }

        /// <summary>Cambia las fechas de una rutina.</summary>
        public OperationResult UpdateRoutine(string routineId, DateTime startDate, DateTime endDate)
        {
            var notAllowed = this.EnsureTrainer();
            if (notAllowed != null)
            {
                return notAllowed;
            }

            var routine = this.InformationService.Routines.FirstOrDefault(r => r.Id == routineId);
            if (routine == null)
            {
                return OperationResult.Fail("La rutina no existe.");
            }

            if (endDate.Date < startDate.Date)
            {
                return OperationResult.Fail("La fecha final no puede ser anterior a la fecha de inicio.");
            }

            routine.StartDate = startDate.Date;
            routine.EndDate = endDate.Date;
            this.InformationService.Save(this.InformationService.Routines);
            return OperationResult.Ok("Rutina actualizada.");
        }

        /// <summary>Elimina una rutina junto con sus ejercicios y sus aumentos.</summary>
        public OperationResult DeleteRoutine(string routineId)
        {
            var notAllowed = this.EnsureTrainer();
            if (notAllowed != null)
            {
                return notAllowed;
            }

            if (this.InformationService.Routines.RemoveAll(r => r.Id == routineId) == 0)
            {
                return OperationResult.Fail("La rutina no existe.");
            }

            this.InformationService.Exercises.RemoveAll(e => e.RoutineId == routineId);
            this.InformationService.RoutineIncreases.RemoveAll(i => i.RoutineId == routineId);
            this.InformationService.Save(this.InformationService.Routines);
            this.InformationService.Save(this.InformationService.Exercises);
            this.InformationService.Save(this.InformationService.RoutineIncreases);
            return OperationResult.Ok("Rutina eliminada.");
        }

        /// <summary>Agrega un ejercicio a una rutina. Si sale bien, el identificador del ejercicio nuevo viene en el resultado.</summary>
        public OperationResult AddExercise(string routineId, string name, int sets, int repetitions, double weight)
        {
            var notAllowed = this.EnsureTrainer();
            if (notAllowed != null)
            {
                return notAllowed;
            }

            if (!this.InformationService.Routines.Any(r => r.Id == routineId))
            {
                return OperationResult.Fail("La rutina no existe.");
            }

            var error = ValidateExercise(name, sets, repetitions, weight);
            if (error != null)
            {
                return OperationResult.Fail(error);
            }

            var id = IdGenerator.Next("E", this.InformationService.Exercises.Select(e => e.Id), 4);
            this.InformationService.Exercises.Add(new Exercise(id, routineId, name.Trim(), CsvFormat.Number(sets), CsvFormat.Number(repetitions), CsvFormat.Number(weight)));
            this.InformationService.Save(this.InformationService.Exercises);
            return OperationResult.Ok("Ejercicio agregado.", id);
        }

        /// <summary>Cambia un ejercicio. Si el peso nuevo es mayor que el anterior, se registra el aumento.</summary>
        public OperationResult UpdateExercise(string exerciseId, int sets, int repetitions, double weight)
        {
            var notAllowed = this.EnsureTrainer();
            if (notAllowed != null)
            {
                return notAllowed;
            }

            var exercise = this.InformationService.Exercises.FirstOrDefault(e => e.Id == exerciseId);
            if (exercise == null)
            {
                return OperationResult.Fail("El ejercicio no existe.");
            }

            var error = ValidateExercise(exercise.Name, sets, repetitions, weight);
            if (error != null)
            {
                return OperationResult.Fail(error);
            }

            if (weight > exercise.Weight)
            {
                this.RecordIncrease(exercise, weight);
            }

            exercise.Sets = sets;
            exercise.Repetitions = repetitions;
            exercise.Weight = weight;
            this.InformationService.Save(this.InformationService.Exercises);
            return OperationResult.Ok("Ejercicio actualizado.");
        }

        /// <summary>Elimina un ejercicio junto con sus aumentos.</summary>
        public OperationResult DeleteExercise(string exerciseId)
        {
            var notAllowed = this.EnsureTrainer();
            if (notAllowed != null)
            {
                return notAllowed;
            }

            if (this.InformationService.Exercises.RemoveAll(e => e.Id == exerciseId) == 0)
            {
                return OperationResult.Fail("El ejercicio no existe.");
            }

            this.InformationService.RoutineIncreases.RemoveAll(i => i.ExerciseId == exerciseId);
            this.InformationService.Save(this.InformationService.Exercises);
            this.InformationService.Save(this.InformationService.RoutineIncreases);
            return OperationResult.Ok("Ejercicio eliminado.");
        }

        private static string? ValidateExercise(string name, int sets, int repetitions, double weight)
        {
            if (string.IsNullOrWhiteSpace(name) || Validation.HasComma(name))
            {
                return "El nombre es obligatorio y no puede tener comas.";
            }

            if (sets <= 0 || repetitions <= 0)
            {
                return "Las series y las repeticiones deben ser mayores que cero.";
            }

            return weight < 0 ? "El peso no puede ser negativo." : null;
        }

        private void RecordIncrease(Exercise exercise, double newWeight)
        {
            var id = IdGenerator.Next("I", this.InformationService.RoutineIncreases.Select(i => i.Id), 3);
            this.InformationService.RoutineIncreases.Add(new RoutineIncrease(
                id,
                exercise.RoutineId,
                exercise.Id,
                CsvFormat.Date(DateTime.Today),
                CsvFormat.Number(exercise.Weight),
                CsvFormat.Number(newWeight)));

            this.InformationService.Save(this.InformationService.RoutineIncreases);
        }
    }
}
