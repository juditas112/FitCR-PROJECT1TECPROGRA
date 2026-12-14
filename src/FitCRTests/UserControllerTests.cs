using FitCRTests.Helpers;

namespace FitCRTests
{
    /// <summary>Pruebas de registro, el perfil y el mantenimiento de usuarios.</summary>
    public class UserControllerTests
    {
        /// <summary>Un registro de usaurio válido crea el usuario y le manda la notificación de bienvenida.</summary>
        [Fact]
        public void Register_ValidData_AddsUserAndWelcomeNotification()
        {
            var controllers = TestWorld.Create();

            var result = controllers.Users.Register("saul", "alvarez", "saul@gmail.com", "11223344", "saul1", "clave1", DateTime.Today.AddYears(-30), 70, 1.75);

            Assert.True(result.Success);
            Assert.Equal("U003", result.Id);
            Assert.Equal(3, controllers.Users.GetAllUsers().Count);
            Assert.Single(controllers.Notifications.GetNotifications("U003"));
        }

        /// <summary>si usiario meete un dato malo dentro del registro le va a tirar propio mensaje de error.</summary>
        [Theory]
        [InlineData("", "saul@gmail.com", "11223344", "saul1", "clave1", "Todos los campos son obligatorios.")]
        [InlineData("sa,ul", "saul@gmail.com", "11223344", "saul1", "clave1", "Los campos no pueden tener comas.")]
        [InlineData("saul", "saul", "11223344", "saul1", "clave1", "El correo no es válido.")]
        [InlineData("saul", "saul@gmail.com", "11223344", "sa", "clave1", "El nombre de usuario necesita al menos 3 caracteres y no puede tener espacios.")]
        [InlineData("saul", "saul@gmail.com", "11223344", "saul1", "123", "La contraseña necesita al menos 4 caracteres.")]
        [InlineData("saul", "saul@gmail.com", "11223344", "user001", "clave1", "Ese nombre de usuario ya está en uso.")]
        [InlineData("saul", "saul@gmail.com", "abc", "saul1", "clave1", "El teléfono no es válido.")]
        public void Register_InvalidData_ReturnsError(string name, string email, string phone, string username, string password, string expectedMessage)
        {
            var controllers = TestWorld.Create();

            var result = controllers.Users.Register(name, "granados", email, phone, username, password, DateTime.Today.AddYears(-30), 70, 1.75);

            Assert.False(result.Success);
            Assert.Equal(expectedMessage, result.Message, ignoreCase: true);
        }

        /// <summary>una persona menor de 12 años no se puede registrar.</summary>
        [Fact]
        public void Register_TooYoung_ReturnsError()
        {
            var controllers = TestWorld.Create();

            var result = controllers.Users.Register("saul", "granados", "saul@gmail.com", "11223344", "saul1", "clave1", DateTime.Today.AddYears(-5), 70, 1.75);

            Assert.False(result.Success);
            Assert.Equal("la edad debe estar entre 12 y 100 años.", result.Message, ignoreCase: true);
        }

        /// <summary>el usuario puede cambiar su correo y su teléfono.</summary>
        [Fact]
        public void UpdateProfile_ValidData_ChangesEmail()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "user001", "pass001");

            var result = controllers.Users.UpdateProfile("U001", "nuevo@gmail.com", "12345678", string.Empty, string.Empty);

            Assert.True(result.Success);
            Assert.Equal("nuevo@gmail.com", controllers.Users.GetUser("U001")!.Email);
        }

        /// <summary>un usuario no puede editar el perfil de otro.</summary>
        [Fact]
        public void UpdateProfile_OtherUser_ReturnsError()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "user001", "pass001");

            var result = controllers.Users.UpdateProfile("U002", "nuevo@gmail.com", "12345678", string.Empty, string.Empty);

            Assert.False(result.Success);
            Assert.Equal("solo puedes editar tu propio perfil.", result.Message, ignoreCase: true);
        }

        /// <summary>para poder cambiar la contraseña tiene que escribir bien la actual.</summary>
        [Fact]
        public void UpdateProfile_WrongCurrentPassword_ReturnsError()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "user001", "pass001");

            var result = controllers.Users.UpdateProfile("U001", "natalia@fitcr.com", "12345678", "malo", "nuevacontraseña1");

            Assert.False(result.Success);
            Assert.Equal("la contraseña actual no es correcta.", result.Message, ignoreCase: true);
        }

        /// <summary>la contraseña nueva no puede ser igual a la actual.</summary>
        [Fact]
        public void UpdateProfile_SamePassword_ReturnsError()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "user001", "pass001");

            var result = controllers.Users.UpdateProfile("U001", "natalia@fitcr.com", "12345678", "pass001", "pass001");

            Assert.False(result.Success);
            Assert.Equal("la contraseña nueva no puede ser igual a la actual.", result.Message, ignoreCase: true);
        }

        /// <summary>con la contraseña actual actulizada se guarda.</summary>
        [Fact]
        public void UpdateProfile_NewPassword_ChangesPassword()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "user001", "pass001");

            var result = controllers.Users.UpdateProfile("U001", "natalia@fitcr.com", "12345678", "pass001", "nuevacontraseña1");

            Assert.True(result.Success);
            Assert.Equal("nuevacontraseña1", controllers.Users.GetUser("U001")!.Password);
        }

        /// <summary>el admin puede restablecer una contraseña en una temporal que siempre empieza con Fit.</summary>
        [Fact]
        public void ResetPassword_AsAdmin_SetsTemporaryPassword()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "admin", "admin123");

            var result = controllers.Users.ResetPassword("U001");

            Assert.True(result.Success);
            Assert.StartsWith("Fit", result.Id);
            Assert.Equal(result.Id, controllers.Users.GetUser("U001")!.Password);
        }

    
        /// <summary>un usuario deshabilitado no puede iniciar sesion y se tiene que comunicar con el admin.</summary>
        [Fact]
        public void SetActive_Deactivate_BlocksLogin()
        {
            var controllers = TestWorld.Create();
            TestWorld.LoginAs(controllers, "admin", "admin123");

            var result = controllers.Users.SetActive("U001", false);

            Assert.True(result.Success);
            Assert.False(controllers.Login.Login("user001", "pass001"));
        }

    }
}