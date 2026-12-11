namespace FitCRController
{
    /// <summary>Resultado de una operación de los controladores, para que las vistas muestren un mensaje sin manejar excepciones.</summary>
    public class OperationResult
    {
        /// <summary>Crea un resultado.</summary>
        /// <param name="success">Indica si la operación salió bien.</param>
        /// <param name="message">Mensaje para mostrar al usuario.</param>
        /// <param name="id">Identificador del elemento creado, si aplica.</param>
        public OperationResult(bool success, string message, string id = "")
        {
            this.Success = success;
            this.Message = message;
            this.Id = id;
        }

        /// <summary>Indica si la operación salió bien.</summary>
        public bool Success { get; }

        /// <summary>Mensaje para mostrar al usuario.</summary>
        public string Message { get; }

        /// <summary>Identificador del elemento creado, vacío si no aplica.</summary>
        public string Id { get; }

        /// <summary>Crea un resultado exitoso.</summary>
        /// <param name="message">Mensaje para mostrar.</param>
        /// <param name="id">Identificador del elemento creado, si aplica.</param>
        /// <returns>El resultado exitoso.</returns>
        public static OperationResult Ok(string message, string id = "")
        {
            return new OperationResult(true, message, id);
        }

        /// <summary>Crea un resultado fallido.</summary>
        /// <param name="message">Motivo del error para mostrar.</param>
        /// <returns>El resultado fallido.</returns>
        public static OperationResult Fail(string message)
        {
            return new OperationResult(false, message);
        }
    }
}
