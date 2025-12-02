using System.Threading;
using NUnit.Framework;
using OpenQA.Selenium;
using Tarea4SeleniumAwesomeQA.Pages;
using Tarea4SeleniumAwesomeQA.Utils;

namespace Tarea4SeleniumAwesomeQA.Tests
{
    [TestFixture]
    public class Hu5
    {
        private IWebDriver driver;
        private CheckoutPage checkoutPage;
        private LoginPage loginPage;

        // Credenciales de usuario registrado (crea un usuario en el sitio primero)
        private const string ValidEmail = "testuser@test.com";
        private const string ValidPassword = "Test123!";

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.GetDriver();
            checkoutPage = new CheckoutPage(driver);
            loginPage = new LoginPage(driver);
        }

        [TearDown]
        public void TearDown()
        {
            DriverFactory.QuitDriver();
        }

        // ========================================
        // CAMINO FELIZ
        // ========================================

        [Test]
        [Category("HU5_CaminoFeliz")]
        public void ProcesoCheckoutCompleto_ConUsuarioLogueado()
        {
            // Arrange - Login primero
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            // Agregar producto
            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("iPhone", 1);

            // Act - Navegar a checkout
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Step 2: Billing Details
            checkoutPage.FillBillingDetails(
                "Juan",
                "Pérez",
                "Calle Principal 123",
                "Santo Domingo",
                "10501",
                "Dominican Republic",
                "Santo Domingo"
            );
            checkoutPage.ClickBillingContinue();

            // Step 3: Delivery Method
            checkoutPage.SelectFlatShippingRate();
            checkoutPage.ClickDeliveryContinue();

            // Step 4: Payment Method
            checkoutPage.SelectCashOnDelivery();
            checkoutPage.AcceptTermsAndConditions();
            checkoutPage.ClickPaymentContinue();

            // Step 5: Confirm Order
            Thread.Sleep(2000);
            Assert.That(checkoutPage.IsOrderSummaryDisplayed(), Is.True,
                "❌ No se mostró el resumen de la orden");
            Assert.That(checkoutPage.IsProductInOrderSummary("iPhone"), Is.True,
                "❌ El producto no está en el resumen");

            checkoutPage.ClickConfirmOrder();

            // Assert
            Assert.That(checkoutPage.IsOrderConfirmed(), Is.True,
                "❌ No se confirmó la orden exitosamente");
            Assert.That(checkoutPage.GetSuccessMessage(), Does.Contain("order"),
                "❌ El mensaje de éxito no es correcto");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_Checkout_Completo_Exito");
        }

        [Test]
        [Category("HU5_CaminoFeliz")]
        public void VerificarResumenOrdenAntesDeConfirmar()
        {
            // Arrange - Login y agregar producto
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("MacBook", 2);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Completar pasos hasta confirm order
            checkoutPage.FillBillingDetails("María", "González", "Av. Independencia 456",
                                           "Santo Domingo", "10501", "Dominican Republic", "Santo Domingo");
            checkoutPage.ClickBillingContinue();
            checkoutPage.SelectFlatShippingRate();
            checkoutPage.ClickDeliveryContinue();
            checkoutPage.SelectCashOnDelivery();
            checkoutPage.AcceptTermsAndConditions();
            checkoutPage.ClickPaymentContinue();
            Thread.Sleep(2000);

            // Assert - Verificar resumen
            Assert.That(checkoutPage.IsOrderSummaryDisplayed(), Is.True,
                " No se mostró la tabla de resumen");
            Assert.That(checkoutPage.IsProductInOrderSummary("MacBook"), Is.True,
                " El producto MacBook no está en el resumen");

            string total = checkoutPage.GetOrderTotal();
            Assert.That(total, Is.Not.Empty, "❌ No se mostró el total de la orden");
            Assert.That(total, Does.Contain("$"), "❌ El total no tiene formato de precio");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_Resumen_Orden");
        }

        [Test]
        [Category("HU5_CaminoFeliz")]
        public void VerificarBotonContinueDespuesDeConfirmar()
        {
            // Arrange - Login y agregar producto
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("iPhone", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Proceso completo de checkout
            checkoutPage.FillBillingDetails("Carlos", "Ramírez", "Calle 7 #89",
                                           "Santo Domingo", "10501", "Dominican Republic", "Santo Domingo");
            checkoutPage.ClickBillingContinue();
            checkoutPage.SelectFlatShippingRate();
            checkoutPage.ClickDeliveryContinue();
            checkoutPage.SelectCashOnDelivery();
            checkoutPage.AcceptTermsAndConditions();
            checkoutPage.ClickPaymentContinue();
            Thread.Sleep(2000);
            checkoutPage.ClickConfirmOrder();

            // Assert
            Assert.That(checkoutPage.IsOrderConfirmed(), Is.True,
                "❌ La orden no se confirmó");
            Assert.That(checkoutPage.IsContinueButtonDisplayed(), Is.True,
                "❌ No se mostró el botón Continue");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_Boton_Continue");
        }

        [Test]
        [Category("HU5_CaminoFeliz")]
        public void VerificarMetodosDeEnvioYPago()
        {
            // Arrange
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("MacBook", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Billing Details
            checkoutPage.FillBillingDetails("Test", "User", "Test Address 123",
                                           "Santo Domingo", "10501", "Dominican Republic", "Santo Domingo");
            checkoutPage.ClickBillingContinue();

            // Act - Verificar Step 3 y Step 4
            checkoutPage.SelectFlatShippingRate();
            checkoutPage.ClickDeliveryContinue();
            checkoutPage.SelectCashOnDelivery();

            // Assert
            Assert.DoesNotThrow(() => checkoutPage.AcceptTermsAndConditions(),
                " No se pudo aceptar términos");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_Metodos_Envio_Pago");
        }

        // ========================================
        // PRUEBA NEGATIVA
        // ========================================

        [Test]
        [Category("HU5_PruebaNegativa")]
        public void IntentarCheckoutSinEstarLogueado()
        {
            // Arrange - Agregar producto sin login
            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("iPhone", 1);

            // Act - Intentar ir a checkout
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Assert - Debe requerir login
            bool needsLogin = checkoutPage.IsLoginRequired() || checkoutPage.IsOnLoginPage();
            Assert.That(needsLogin, Is.True,
                " El sistema debería requerir login para checkout");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_Sin_Login");
        }

        [Test]
        [Category("HU5_PruebaNegativa")]
        public void IntentarCheckoutSinProductosEnCarrito()
        {
            // Arrange - Login sin agregar productos
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            // Act - Intentar ir directamente a checkout
            checkoutPage.GoToCheckoutPage();
            Thread.Sleep(2000);

            // Assert
            bool hasError = checkoutPage.AreErrorsDisplayed();
            bool notOnCheckout = !checkoutPage.IsOnCheckoutPage();

            Assert.That(hasError || notOnCheckout, Is.True,
                " El sistema debería rechazar checkout sin productos");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_Sin_Productos");
        }

        [Test]
        [Category("HU5_PruebaNegativa")]
        public void IntentarAvanzarSinCompletarCamposObligatorios()
        {
            // Arrange
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("iPhone", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Act - Intentar continuar sin llenar campos
            checkoutPage.ClickBillingContinue();
            Thread.Sleep(2000);

            // Assert
            Assert.That(checkoutPage.AreErrorsDisplayed(), Is.True,
                " No se mostraron errores al dejar campos vacíos");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_Campos_Vacios");
        }

        [Test]
        [Category("HU5_PruebaNegativa")]
        public void IntentarConfirmarSinAceptarTerminos()
        {
            // Arrange
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("MacBook", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Completar hasta payment method
            checkoutPage.FillBillingDetails("Pedro", "López", "Calle 10 #23",
                                           "Santo Domingo", "10501", "Dominican Republic", "Santo Domingo");
            checkoutPage.ClickBillingContinue();
            checkoutPage.SelectFlatShippingRate();
            checkoutPage.ClickDeliveryContinue();
            checkoutPage.SelectCashOnDelivery();

            // Act - NO aceptar términos
            checkoutPage.ClickPaymentContinue();
            Thread.Sleep(2000);

            // Assert
            Assert.That(checkoutPage.IsTermsErrorDisplayed() || checkoutPage.AreErrorsDisplayed(),
                Is.True, " No se mostró error por no aceptar términos");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_Sin_Aceptar_Terminos");
        }

        // ========================================
        // PRUEBA DE LÍMITES
        // ========================================

        [Test]
        [Category("HU5_PruebaLimites")]
        public void DireccionConUnCaracter()
        {
            // Arrange
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("iPhone", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Act - Dirección con 1 carácter
            checkoutPage.FillBillingDetails("J", "P", "A", "S", "1", "Dominican Republic", "Santo Domingo");
            checkoutPage.ClickBillingContinue();
            Thread.Sleep(2000);

            // Assert
            Assert.That(checkoutPage.AreErrorsDisplayed(), Is.True,
                " El sistema debería rechazar campos con 1 solo carácter");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_Direccion_1_Caracter");
        }

        [Test]
        [Category("HU5_PruebaLimites")]
        public void DireccionCon128Caracteres()
        {
            // Arrange
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("MacBook", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Act
            string longAddress = new string('A', 128);
            checkoutPage.FillBillingDetails("Juan", "Pérez", longAddress,
                                           "Santo Domingo", "10501", "Dominican Republic", "Santo Domingo");
            checkoutPage.ClickBillingContinue();
            Thread.Sleep(2000);

            // Assert
            Assert.DoesNotThrow(() => checkoutPage.AreErrorsDisplayed(),
                " El sistema crasheó con dirección de 128 caracteres");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_Direccion_128_Caracteres");
        }

        [Test]
        [Category("HU5_PruebaLimites")]
        public void CityConCaracteresEspeciales()
        {
            // Arrange
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("iPhone", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Act
            checkoutPage.FillBillingDetails("María", "González", "Calle 123",
                                           "@#$%City!!", "10501", "Dominican Republic", "Santo Domingo");
            checkoutPage.ClickBillingContinue();
            Thread.Sleep(2000);

            // Assert
            Assert.That(checkoutPage.AreErrorsDisplayed(), Is.True,
                " El sistema debería rechazar ciudad con caracteres especiales");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_City_Caracteres_Especiales");
        }

        [Test]
        [Category("HU5_PruebaLimites")]
        public void PostCodeConLetras()
        {
            // Arrange
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("MacBook", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Act
            checkoutPage.FillBillingDetails("Carlos", "Ramírez", "Av. Principal 789",
                                           "Santo Domingo", "ABC", "Dominican Republic", "Santo Domingo");
            checkoutPage.ClickBillingContinue();
            Thread.Sleep(2000);

            // Assert
            Assert.DoesNotThrow(() => checkoutPage.AreErrorsDisplayed(),
                " El sistema crasheó con código postal alfabético");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_PostCode_Letras");
        }

        [Test]
        [Category("HU5_PruebaLimites")]
        public void PostCodeConNumeros()
        {
            // Arrange
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("iPhone", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Act
            checkoutPage.FillBillingDetails("Ana", "Martínez", "Calle 45 #67",
                                           "Santo Domingo", "12345", "Dominican Republic", "Santo Domingo");
            checkoutPage.ClickBillingContinue();
            Thread.Sleep(2000);

            // Assert
            Assert.DoesNotThrow(() => checkoutPage.SelectFlatShippingRate(),
                " No se pudo continuar con código postal numérico válido");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_PostCode_Numeros");
        }

        [Test]
        [Category("HU5_PruebaLimites")]
        public void PostCodeVacio()
        {
            // Arrange
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("MacBook", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Act
            checkoutPage.FillBillingDetails("Luis", "Fernández", "Calle 90 #12",
                                           "Santo Domingo", "", "Dominican Republic", "Santo Domingo");
            checkoutPage.ClickBillingContinue();
            Thread.Sleep(2000);

            // Assert
            Assert.That(checkoutPage.AreErrorsDisplayed(), Is.True,
                " El sistema debería rechazar código postal vacío");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_PostCode_Vacio");
        }

        [Test]
        [Category("HU5_PruebaLimites")]
        public void FirstNameCon50Caracteres()
        {
            // Arrange
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("iPhone", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Act
            string longName = new string('J', 50);
            checkoutPage.FillBillingDetails(longName, "Pérez", "Calle 123",
                                           "Santo Domingo", "10501", "Dominican Republic", "Santo Domingo");
            checkoutPage.ClickBillingContinue();
            Thread.Sleep(2000);

            // Assert
            Assert.DoesNotThrow(() => checkoutPage.SelectFlatShippingRate(),
                " El sistema no manejó correctamente nombre de 50 caracteres");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_FirstName_50_Caracteres");
        }

        [Test]
        [Category("HU5_PruebaLimites")]
        public void CamposConEspaciosEnBlanco()
        {
            // Arrange
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("MacBook", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Act - Llenar con espacios
            checkoutPage.FillBillingDetails("   ", "   ", "   ",
                                           "   ", "   ", "Dominican Republic", "Santo Domingo");
            checkoutPage.ClickBillingContinue();
            Thread.Sleep(2000);

            // Assert
            Assert.That(checkoutPage.AreErrorsDisplayed(), Is.True,
                " El sistema debería rechazar campos con solo espacios");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_Espacios_Blancos");
        }

        [Test]
        [Category("HU5_PruebaLimites")]
        public void VerificarDiferentesPaisesYRegiones()
        {
            // Arrange
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("iPhone", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Act - Probar con país diferente
            checkoutPage.FillBillingDetails("Test", "User", "123 Main St",
                                           "New York", "10001", "United States", "New York");
            checkoutPage.ClickBillingContinue();
            Thread.Sleep(2000);

            // Assert
            Assert.DoesNotThrow(() => checkoutPage.SelectFlatShippingRate(),
                " El sistema no manejó correctamente otro país/región");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_Diferentes_Paises");
        }

        [Test]
        [Category("HU5_PruebaLimites")]
        public void CheckoutConMultiplesProductos()
        {
            // Arrange
            loginPage.GoToLoginPage();
            loginPage.Login(ValidEmail, ValidPassword);
            Thread.Sleep(2000);

            checkoutPage.GoToHomePage();
            checkoutPage.SearchAndAddProduct("iPhone", 2);
            checkoutPage.SearchAndAddProduct("MacBook", 1);
            checkoutPage.NavigateToCheckoutFromCart();
            Thread.Sleep(2000);

            // Act - Completar checkout
            checkoutPage.FillBillingDetails("Multiple", "Products", "Address 999",
                                           "Santo Domingo", "10501", "Dominican Republic", "Santo Domingo");
            checkoutPage.ClickBillingContinue();
            checkoutPage.SelectFlatShippingRate();
            checkoutPage.ClickDeliveryContinue();
            checkoutPage.SelectCashOnDelivery();
            checkoutPage.AcceptTermsAndConditions();
            checkoutPage.ClickPaymentContinue();
            Thread.Sleep(2000);

            // Assert
            Assert.That(checkoutPage.IsOrderSummaryDisplayed(), Is.True,
                " No se mostró el resumen con múltiples productos");
            Assert.That(checkoutPage.IsProductInOrderSummary("iPhone"), Is.True,
                " iPhone no está en el resumen");
            Assert.That(checkoutPage.IsProductInOrderSummary("MacBook"), Is.True,
                " MacBook no está en el resumen");

            ScreenshotHelper.TakeScreenshot(driver, "HU5_Multiples_Productos");
        }
    }
}