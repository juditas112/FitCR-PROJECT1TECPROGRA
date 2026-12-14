using FitCRController;
using FitCRModels;

namespace FitCRTests.Helpers
{
    /// <summary>Crea un gimnasio pequeño y siempre igual para las pruebas: un entrenador, dos usuarios y un administrador. Lo demás (visitas, rutinas, etc.) empieza vacío y cada prueba agrega lo que necesita.</summary>
    public static class TestWorld
    {
        /// <summary>Identificador del entrenador de prueba (entrenador del gimnasio).</summary>
        public const string TrainerId = "T001";

        /// <summary>Identificador del primer usuario de prueba.</summary>
        public const string UserId = "U001";

        /// <summary>Identificador del segundo usuario de prueba.</summary>
        public const string OtherUserId = "U002";

        /// <summary>Identificador del administrador de prueba.</summary>
        public const string AdminId = "A001";

        /// <summary>Crea los controladores con los datos de prueba y sin ninguna sesión iniciada.</summary>
        /// <returns>El contenedor de controladores listo para usar.</returns>
        public static ControllerContainer Create()
        {
            return Create(out _);
        }

        /// <summary>Crea los controladores con los datos de prueba y también devuelve el manejador de datos, por si la prueba quiere revisar los guardados.</summary>
        /// <param name="handler">El manejador de datos en memoria que usan los controladores.</param>
        /// <returns>El contenedor de controladores listo para usar.</returns>
        public static ControllerContainer Create(out InMemoryDataHandler handler)
        {
            handler = new InMemoryDataHandler();
            handler.Seed(new[]
            {
                new Trainer(TrainerId, "Sofia", "Alvarado", "sofia@fitcr.com", "82721960", "trainer001", "pass001", "1", "1"),
            });
            handler.Seed(new[]
            {
                new BasicUser(UserId, "Natalia", "Araya", "natalia@fitcr.com", "65419851", "user001", "pass001", "0", "1990-10-23", "80.9", "1.85", TrainerId),
                new BasicUser(OtherUserId, "Ricardo", "Morales", "ricardo@fitcr.com", "79712997", "user002", "pass002", "0", "1991-08-16", "77.8", "1.74", TrainerId),
            });
            handler.Seed(new[]
            {
                new Administrator(AdminId, "Admin", "Fit", "admin@fitcr.com", "88888888", "admin", "admin123", "2"),
            });

            return new ControllerContainer(handler);
        }

        /// <summary>Inicia sesión como una persona de prueba, para las operaciones que lo exigen (entrenador o administrador).</summary>
        /// <param name="controllers">Contenedor de controladores.</param>
        /// <param name="username">Nombre de usuario.</param>
        /// <param name="password">Contraseña.</param>
        public static void LoginAs(ControllerContainer controllers, string username, string password)
        {
            controllers.Login.Login(username, password);
        }
    }
}
