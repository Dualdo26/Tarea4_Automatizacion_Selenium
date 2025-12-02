using System;
using NUnit.Framework;
using OpenQA.Selenium;
using Tarea4SeleniumAwesomeQA.Pages;
using Tarea4SeleniumAwesomeQA.Utils;

namespace Tarea4SeleniumAwesomeQA.Tests
{
    [TestFixture]
    public class Hu1 
    {
        private IWebDriver driver;
        private RegisterPage registerPage;
        private LoginPage loginPage;

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.GetDriver();
            registerPage = new RegisterPage(driver);
            loginPage = new LoginPage(driver);
        }

        [TearDown]
        public void TearDown()
        {

            DriverFactory.QuitDriver();
        }

       


        [Test, Order(1)]
        [Category("CaminoFeliz")]
        [Description("HU-1: Registro exitoso con todos los datos válidos")]
        public void Test01_RegistroExitoso()
        {
            string email = $"test{DateTimeOffset.Now.ToUnixTimeSeconds()}@example.com";

            registerPage.GoToRegisterPage();
            registerPage.FillRegistrationForm("Test", "User", email, "1234567890", "Pass1234");
            registerPage.AcceptPrivacyPolicy();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_Registro_AntesSumbit");

            registerPage.ClickContinue();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_Registro_Exitoso");

            Assert.That(registerPage.IsRegistrationSuccessful(), Is.True,
                "El registro no fue exitoso");

            Console.WriteLine($"Registro exitoso con email: {email}");
        }

        [Test, Order(2)]
        [Category("CaminoFeliz")]
        [Description("HU-1: Login exitoso con credenciales válidas")]
        public void Test02_LoginExitoso()
        {
            string email = $"test{DateTimeOffset.Now.ToUnixTimeSeconds()}@example.com";
            string password = "Pass1234";

            registerPage.GoToRegisterPage();
            registerPage.FillRegistrationForm("Test", "User", email, "1234567890", password);
            registerPage.AcceptPrivacyPolicy();
            registerPage.ClickContinue();

            System.Threading.Thread.Sleep(2000);

            loginPage.Logout();

            loginPage.GoToLoginPage();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_Login_AntesSumbit");

            loginPage.Login(email, password);

            ScreenshotHelper.TakeScreenshot(driver, "HU1_Login_Exitoso");

            Assert.That(loginPage.IsLoginSuccessful(), Is.True,
                "El login no fue exitoso");

            Console.WriteLine($"Login exitoso con email: {email}");
        }

        [Test, Order(3)]
        [Category("PruebaNegativa")]
        [Description("HU-1: Registro con email duplicado debe fallar")]
        public void Test03_RegistroEmailDuplicado()
        {
            string email = "test@test.com";

            registerPage.GoToRegisterPage();
            registerPage.FillRegistrationForm("Test", "User", email, "1234567890", "Pass1234");
            registerPage.AcceptPrivacyPolicy();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_EmailDuplicado_Antes");

            registerPage.ClickContinue();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_EmailDuplicado_Error");

            Assert.That(registerPage.IsErrorDisplayed(), Is.True,
                "No se mostró mensaje de error para email duplicado");

            string errorMsg = registerPage.GetErrorMessage();
            Assert.That(errorMsg, Does.Contain("E-Mail Address is already registered"),
                $"Mensaje de error incorrecto: {errorMsg}");

            Console.WriteLine("Error de email duplicado mostrado correctamente");
        }

        [Test, Order(4)]
        [Category("PruebaNegativa")]
        [Description("HU-1: Login con credenciales inválidas debe fallar")]
        public void Test04_LoginCredencialesInvalidas()
        {
            string email = "noexiste@test.com";
            string password = "WrongPass123";

            loginPage.GoToLoginPage();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_LoginInvalido_Antes");

            loginPage.Login(email, password);

            ScreenshotHelper.TakeScreenshot(driver, "HU1_LoginInvalido_Error");

            Assert.That(loginPage.IsErrorDisplayed(), Is.True,
                "No se mostró mensaje de error para credenciales inválidas");

            string errorMsg = loginPage.GetErrorMessage();
            Assert.That(errorMsg, Does.Contain("No match for E-Mail Address and/or Password"),
                $"Mensaje de error incorrecto: {errorMsg}");

            Console.WriteLine("Error de credenciales inválidas mostrado correctamente");
        }

        [Test, Order(5)]
        [Category("PruebaNegativa")]
        [Description("HU-1: Registro con contraseñas que no coinciden debe fallar")]
        public void Test05_RegistroPasswordsNoCoinciden()
        {
            string email = $"test{DateTimeOffset.Now.ToUnixTimeSeconds()}@example.com";

            registerPage.GoToRegisterPage();

            driver.FindElement(By.Id("input-firstname")).SendKeys("Test");
            driver.FindElement(By.Id("input-lastname")).SendKeys("User");
            driver.FindElement(By.Id("input-email")).SendKeys(email);
            driver.FindElement(By.Id("input-telephone")).SendKeys("1234567890");
            driver.FindElement(By.Id("input-password")).SendKeys("Pass1234");
            driver.FindElement(By.Id("input-confirm")).SendKeys("Pass5678");

            registerPage.AcceptPrivacyPolicy();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_PasswordNoCoincide_Antes");

            registerPage.ClickContinue();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_PasswordNoCoincide_Error");

            Assert.That(registerPage.IsErrorDisplayed(), Is.True,
                "No se mostró mensaje de error para passwords que no coinciden");

            Console.WriteLine("Error de passwords no coinciden mostrado correctamente");
        }

        [Test, Order(6)]
        [Category("PruebaDeLimites")]
        [Description("HU-1: Registro con password de 3 caracteres (inválido)")]
        public void Test06_RegistroPasswordCorto()
        {
            string email = $"test{DateTimeOffset.Now.ToUnixTimeSeconds()}@example.com";

            registerPage.GoToRegisterPage();

            driver.FindElement(By.Id("input-firstname")).SendKeys("Test");
            driver.FindElement(By.Id("input-lastname")).SendKeys("User");
            driver.FindElement(By.Id("input-email")).SendKeys(email);
            driver.FindElement(By.Id("input-telephone")).SendKeys("1234567890");
            driver.FindElement(By.Id("input-password")).SendKeys("123");
            driver.FindElement(By.Id("input-confirm")).SendKeys("123");

            registerPage.AcceptPrivacyPolicy();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_PasswordCorto_Antes");

            registerPage.ClickContinue();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_PasswordCorto_Error");

            Assert.That(registerPage.IsErrorDisplayed(), Is.True,
                "No se mostró mensaje de error para password corto");

            string errorMsg = registerPage.GetErrorMessage();
            Assert.That(errorMsg, Does.Contain("between 4 and 20 characters"),
                $"Mensaje de error incorrecto: {errorMsg}");

            Console.WriteLine("Error de password corto (3 chars) mostrado correctamente");
        }

        [Test, Order(7)]
        [Category("PruebaDeLimites")]
        [Description("HU-1: Registro con password de 4 caracteres (válido mínimo)")]
        public void Test07_RegistroPasswordMinimoValido()
        {
            string email = $"test{DateTimeOffset.Now.ToUnixTimeSeconds()}@example.com";

            registerPage.GoToRegisterPage();
            registerPage.FillRegistrationForm("Test", "User", email, "1234567890", "1234");
            registerPage.AcceptPrivacyPolicy();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_Password4Chars_Antes");

            registerPage.ClickContinue();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_Password4Chars_Exitoso");

            Assert.That(registerPage.IsRegistrationSuccessful(), Is.True,
                "El registro con password de 4 caracteres debería ser exitoso");

            Console.WriteLine("Registro exitoso con password de 4 caracteres");
        }

        [Test, Order(8)]
        [Category("PruebaDeLimites")]
        [Description("HU-1: Registro con password de 20 caracteres (válido máximo)")]
        public void Test08_RegistroPasswordMaximoValido()
        {
            string email = $"test{DateTimeOffset.Now.ToUnixTimeSeconds()}@example.com";
            string password20 = "12345678901234567890";

            registerPage.GoToRegisterPage();
            registerPage.FillRegistrationForm("Test", "User", email, "1234567890", password20);
            registerPage.AcceptPrivacyPolicy();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_Password20Chars_Antes");

            registerPage.ClickContinue();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_Password20Chars_Exitoso");

            Assert.That(registerPage.IsRegistrationSuccessful(), Is.True,
                "El registro con password de 20 caracteres debería ser exitoso");

            Console.WriteLine("Registro exitoso con password de 20 caracteres");
        }

        [Test, Order(9)]
        [Category("PruebaDeLimites")]
        [Description("HU-1: Registro con password de 21 caracteres (inválido)")]
        public void Test09_RegistroPasswordLargo()
        {
            string email = $"test{DateTimeOffset.Now.ToUnixTimeSeconds()}@example.com";
            string password21 = "123456789012345678901";

            registerPage.GoToRegisterPage();

            driver.FindElement(By.Id("input-firstname")).SendKeys("Test");
            driver.FindElement(By.Id("input-lastname")).SendKeys("User");
            driver.FindElement(By.Id("input-email")).SendKeys(email);
            driver.FindElement(By.Id("input-telephone")).SendKeys("1234567890");
            driver.FindElement(By.Id("input-password")).SendKeys(password21);
            driver.FindElement(By.Id("input-confirm")).SendKeys(password21);

            registerPage.AcceptPrivacyPolicy();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_Password21Chars_Antes");

            registerPage.ClickContinue();

            ScreenshotHelper.TakeScreenshot(driver, "HU1_Password21Chars_Error");

            Assert.That(registerPage.IsErrorDisplayed(), Is.True,
                "No se mostró mensaje de error para password largo");

            Console.WriteLine("Error de password largo (21 chars) mostrado correctamente");
        }


    }
}