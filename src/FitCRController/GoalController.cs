using FitCRController.Abstractions;
using FitCRModels;
using FitCRModels.Enums;

namespace FitCRController
{
    /// <summary>Controlador de las metas de los usuarios. Es el contexto del patrón Strategy: guarda las estrategias de metas por medio de la interfaz IGoalStrategy y les delega cómo se cumple cada tipo de meta.</summary>
    public class GoalController : BaseController
    {
        private const int MaxDescriptionLength = 100;

        private readonly BadgeController badgeController;
        private readonly List<IGoalStrategy> strategies;

        /// <summary>Crea el controlador con las estrategias que va a usar.</summary>
        /// <param name="informationService">Datos compartidos del sistema.</param>
        /// <param name="badgeController">Se usa para dar la insignia de logro cuando se cumple una meta.</param>
        /// <param name="strategies">Una estrategia por cada tipo de meta, que recibe del cliente (ControllerContainer).</param>
        public GoalController(InformationService informationService, BadgeController badgeController, IEnumerable<IGoalStrategy> strategies)
            : base(informationService)
        {
            this.badgeController = badgeController;
            this.strategies = strategies.ToList();
        }

        /// <summary>Obtiene las metas de un usuario, primero las de fecha límite más cercana.</summary>
        public List<Goal> GetGoals(string userId)
        {
            return this.InformationService.Goals
                .Where(g => g.UserId == userId)
                .OrderBy(g => g.Deadline)
                .ToList();
        }

        /// <summary>Obtiene los tipos de meta que se pueden crear, con el nombre para mostrar.</summary>
        public List<KeyValuePair<GoalType, string>> GetGoalTypes()
        {
            return this.strategies.Select(strategy => new KeyValuePair<GoalType, string>(strategy.GoalType, strategy.DisplayName)).ToList();
        }

        /// <summary>Obtiene el nombre para mostrar de un tipo de meta. Si no hay estrategia para ese tipo, devuelve el nombre del enum.</summary>
        /// <param name="type">Tipo de meta.</param>
        /// <returns>El nombre para mostrar.</returns>
        public string GetGoalTypeName(GoalType type)
        {
            return this.GetStrategy(type)?.DisplayName ?? type.ToString();
        }

        /// <summary>Agrega una meta para un usuario. La meta se rechaza si con los datos actuales del usuario ya estaría cumplida.</summary>
        /// <param name="userId">Identificador del usuario.</param>
        /// <param name="type">Tipo de meta.</param>
        /// <param name="targetValue">Número que se compara con las mediciones o las visitas para saber si se cumplió.</param>
        /// <param name="deadline">Fecha límite, tiene que ser futura.</param>
        /// <param name="description">Texto de la meta, por ejemplo "Subir 10 kg de músculo". Es opcional.</param>
        /// <returns>El resultado de la operación con el identificador de la meta creada.</returns>
        public OperationResult AddGoal(string userId, GoalType type, double targetValue, DateTime deadline, string description = "")
        {
            if (!this.InformationService.Users.Any(u => u.Id == userId))
            {
                return OperationResult.Fail("El usuario no existe.");
            }

            if (this.GetStrategy(type) == null)
            {
                return OperationResult.Fail("Este tipo de meta no está disponible.");
            }

            if (targetValue <= 0)
            {
                return OperationResult.Fail("El valor de la meta debe ser mayor que cero.");
            }

            if (deadline.Date <= DateTime.Today)
            {
                return OperationResult.Fail("La fecha límite debe ser una fecha futura.");
            }

            if (Validation.HasComma(description) || description.Length > MaxDescriptionLength)
            {
                return OperationResult.Fail($"La meta escrita no puede tener comas ni más de {MaxDescriptionLength} caracteres.");
            }

            var id = IdGenerator.Next("O", this.InformationService.Goals.Select(g => g.Id), 3);
            var goal = new Goal(id, userId, CsvFormat.Code(type), CsvFormat.Number(targetValue), CsvFormat.Date(deadline), bool.FalseString, description.Trim());
            if (this.IsReached(goal))
            {
                return OperationResult.Fail("Con tus datos actuales esa meta ya estaría cumplida. Escoge un valor más exigente.");
            }

            this.InformationService.Goals.Add(goal);
            this.InformationService.Save(this.InformationService.Goals);
            this.EvaluateGoals(userId);
            return OperationResult.Ok("Meta agregada.", id);
        }

        /// <summary>Revisa las metas abiertas de un usuario. Marca las que se cumplieron y da su insignia. Devuelve las metas que se cumplieron en esta revisión.</summary>
        public List<Goal> EvaluateGoals(string userId)
        {
            var achieved = this.InformationService.Goals
                .Where(g => g.UserId == userId && !g.IsAchieved && g.Deadline.Date >= DateTime.Today)
                .Where(this.IsReached)
                .ToList();

            if (achieved.Count > 0)
            {
                achieved.ForEach(goal => goal.IsAchieved = true);
                this.InformationService.Save(this.InformationService.Goals);
                achieved.ForEach(goal => this.badgeController.AwardAchievementBadge(goal.UserId, this.GetStrategy(goal.GoalType)!.BadgeName));
            }

            return achieved;
        }

        private IGoalStrategy? GetStrategy(GoalType type)
        {
            return this.strategies.FirstOrDefault(strategy => strategy.GoalType == type);
        }

        private bool IsReached(Goal goal)
        {
            return this.GetStrategy(goal.GoalType)?.IsReached(goal, this.InformationService) ?? false;
        }
    }
}
