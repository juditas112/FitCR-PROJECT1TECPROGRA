using FitCRModels.Enums;

namespace FitCRController
{
    /// <summary>Clase base de los controladores, para que ninguno repita cómo recibe el servicio de información.</summary>
    public abstract class BaseController
    {
        /// <summary>Guarda el servicio de información que comparten todos los controladores.</summary>
        /// <param name="informationService">Servicio con los datos de la aplicación.</param>
        protected BaseController(InformationService informationService)
        {
            this.InformationService = informationService;
        }

        /// <summary>Servicio con las listas de datos y la persona que inició sesión.</summary>
        public InformationService InformationService { get; set; }

        /// <summary>Revisa que quien inició sesión sea un administrador.</summary>
        /// <returns>Un resultado fallido si no lo es, o null si la operación puede continuar.</returns>
        protected OperationResult? EnsureAdmin()
        {
            return this.InformationService.CurrentPerson?.Role == Role.Admin
                ? null
                : OperationResult.Fail("Solo un administrador puede hacer esta operación.");
        }

        /// <summary>Revisa que quien inició sesión sea un entrenador.</summary>
        /// <returns>Un resultado fallido si no lo es, o null si la operación puede continuar.</returns>
        protected OperationResult? EnsureTrainer()
        {
            return this.InformationService.CurrentPerson?.Role == Role.Trainer
                ? null
                : OperationResult.Fail("Solo un entrenador puede hacer esta operación.");
        }
    }
}
