using FitCRModels.Enums;
using FitCRTests.Helpers;

namespace FitCRTests
{
    /// <summary>pruebas de inicio y cierre de sesión, para verificar que el login de usairo esten debidamente hechos </summary>
    public class LoginControllerTests
    {
        /// <summary>Aqui tiene que poner el usuario y la contraseña bien para pdoer entrar el sistema.</summary>
        [Fact]
        public void Login_CorrectCredentials_ReturnsTrue()
        {
            var controllers = TestWorld.Create();

            var result = controllers.Login.Login("user001", "pass001");

            Assert.True(result);
        }

        /// <summary>si se pone mal la contraseña, le va a dar un eroor al usuario tanto si esta mal escrita o si no es la contraseña actual.</summary>
        [Fact]
        public void Login_WrongPassword_ReturnsFalse()
        {
            var controllers = TestWorld.Create();

            var result = controllers.Login.Login("user001", "malo");

            Assert.False(result);
            Assert.Equal("Usuario o contraseña incorrectos.", controllers.Login.LastError);
        }

        /// <summary>se puede iniciar sesion con el correo.</summary>
        [Fact]
        public void Login_WithEmail_ReturnsTrue()
        {
            var controllers = TestWorld.Create();

            var result = controllers.Login.Login("natalia@fitcr.com", "pass001");

            Assert.True(result);
        }

        /// <summary>si el usuairo no pone nada en el inicio pues ovbiamente no va a poder iniciar el programa, a menos que haga un nuevo login o ponga su usuario y contraseña .</summary>
        [Fact]
        public void Login_EmptyFields_ReturnsFalse()
        {
            var controllers = TestWorld.Create();

            var result = controllers.Login.Login(string.Empty, string.Empty);

            Assert.False(result);
            Assert.Equal("escribe tu usuario y tu contraseña.", controllers.Login.LastError, ignoreCase: true);
        }

        /// <summary>un usuario que este deshabilitado no va a poder entrar aunque la contraseña sea correcta.</summary>
        [Fact]
        public void Login_InactiveUser_ReturnsFalse()
        {
            var controllers = TestWorld.Create();
            controllers.InformationService.Users[0].IsActive = false;

            var result = controllers.Login.Login("user001", "pass001");

            Assert.False(result);
            Assert.Null(controllers.InformationService.CurrentPerson);
            Assert.Equal("tu cuenta está desactivada. habla con el administrador.", controllers.Login.LastError, ignoreCase: true);
        }

        /// <summary>el admin inicia sesion.</summary>
        [Fact]
        public void Login_Admin_HasAdminRole()
        {
            var controllers = TestWorld.Create();

            controllers.Login.Login("admin", "admin123");

            Assert.Equal(Role.Admin, controllers.InformationService.CurrentPerson!.Role);
        }

        /// <summary>Un usuario que no existe recibe el mismo mensaje que una contraseña mala, para no revelar cuál de los dos datos falló.</summary>
        [Fact]
        public void Login_UnknownUser_ReturnsSameErrorAsWrongPassword()
        {
            var controllers = TestWorld.Create();

            var unknownUserResult = controllers.Login.Login("noexiste", "pass001");
            var unknownUserError = controllers.Login.LastError;
            var wrongPasswordResult = controllers.Login.Login("user001", "incorrecta");
            var wrongPasswordError = controllers.Login.LastError;

            Assert.False(unknownUserResult);
            Assert.False(wrongPasswordResult);
            Assert.Equal("Usuario o contraseña incorrectos.", unknownUserError);
            Assert.Equal(wrongPasswordError, unknownUserError);
        }
    }
}