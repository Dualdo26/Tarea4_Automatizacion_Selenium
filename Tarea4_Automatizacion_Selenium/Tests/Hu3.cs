using System.Threading;
using NUnit.Framework;
using OpenQA.Selenium;
using Tarea4SeleniumAwesomeQA.Pages;
using Tarea4SeleniumAwesomeQA.Utils;

namespace Tarea4SeleniumAwesomeQA.Tests
{
    [TestFixture]
    public class Hu3 
    {
        private IWebDriver driver;
        private ProductPage productPage;

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.GetDriver();
            productPage = new ProductPage(driver);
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
        [Category("HU3_CaminoFeliz")]
        public void AgregarMacBookAlCarrito()
        {
            // Arrange
            productPage.GoToHomePage();
            productPage.SearchProduct("MacBook");

            // Act
            productPage.ClickOnProduct("MacBook");
            Thread.Sleep(1000); // Esperar a que cargue la página del producto
            productPage.ClickAddToCart();

            // Assert
            Assert.That(productPage.IsSuccessMessageDisplayed(), Is.True,
                " No se mostró el mensaje de éxito");
            Assert.That(productPage.GetSuccessMessage(), Does.Contain("Success"),
                " El mensaje no contiene 'Success'");
            Assert.That(productPage.GetSuccessMessage(), Does.Contain("MacBook"),
                " El mensaje no menciona el producto MacBook");

            ScreenshotHelper.TakeScreenshot(driver, "HU3_Agregar_MacBook_Exito");
        }

        [Test]
        [Category("HU3_CaminoFeliz")]
        public void VerificarContadorCarritoActualizado()
        {
            // Arrange
            productPage.GoToHomePage();
            productPage.SearchProduct("MacBook");
            productPage.ClickOnProduct("MacBook");
            Thread.Sleep(1000);

            // Act
            productPage.ClickAddToCart();
            Thread.Sleep(2000); // Esperar actualización del carrito

            // Assert
            string cartTotal = productPage.GetCartTotal();
            Assert.That(cartTotal, Does.Contain("1 item"),
                " El contador del carrito no muestra '1 item'");
            Assert.That(cartTotal, Does.Contain("$"),
                " El carrito no muestra el precio");

            ScreenshotHelper.TakeScreenshot(driver, "HU3_Contador_Carrito_Actualizado");
        }

        [Test]
        [Category("HU3_CaminoFeliz")]
        public void VerificarDropdownCarritoConProducto()
        {
            // Arrange
            productPage.GoToHomePage();
            productPage.SearchProduct("MacBook");
            productPage.ClickOnProduct("MacBook");
            Thread.Sleep(1000);
            productPage.ClickAddToCart();
            Thread.Sleep(2000);

            // Act
            productPage.OpenCartDropdown();

            // Assert
            Assert.That(productPage.IsCartDropdownDisplayed(), Is.True,
                " El dropdown del carrito no se mostró");
            Assert.That(productPage.IsProductInCart("MacBook"), Is.True,
                " El producto MacBook no está en el dropdown del carrito");
            Assert.That(productPage.AreViewCartAndCheckoutButtonsVisible(), Is.True,
                " Los botones View Cart y Checkout no están visibles");

            ScreenshotHelper.TakeScreenshot(driver, "HU3_Dropdown_Carrito");
        }

        [Test]
        [Category("HU3_CaminoFeliz")]
        public void AgregarProductoConCantidadPersonalizada()
        {
            // Arrange
            productPage.GoToHomePage();
            productPage.SearchProduct("MacBook");
            productPage.ClickOnProduct("MacBook");
            Thread.Sleep(1000);

            // Act
            productPage.SetQuantity(3);
            productPage.ClickAddToCart();
            Thread.Sleep(2000);

            // Assert
            Assert.That(productPage.IsSuccessMessageDisplayed(), Is.True,
                " No se mostró el mensaje de éxito");
            string cartTotal = productPage.GetCartTotal();
            Assert.That(cartTotal, Does.Contain("3 item"),
                " El carrito no refleja la cantidad de 3 items");

            ScreenshotHelper.TakeScreenshot(driver, "HU3_Cantidad_Personalizada");
        }

        // ========================================
        // PRUEBA NEGATIVA
        // ========================================

        [Test]
        [Category("HU3_PruebaNegativa")]
        public void AgregarProductoConOpcionesRequeridas_SinSeleccionar()
        {
            // Arrange - Apple Cinema 30" requiere opciones
            productPage.GoToHomePage();
            productPage.SearchProduct("Apple Cinema 30");
            productPage.ClickOnProduct("Apple Cinema");
            Thread.Sleep(1000);

            // Act
            productPage.ClickAddToCart();
            Thread.Sleep(1000);

            // Assert
            Assert.That(productPage.IsRequiredOptionErrorDisplayed() || productPage.IsErrorMessageDisplayed(),
                Is.True, " No se mostró el mensaje de error por opciones requeridas");

            ScreenshotHelper.TakeScreenshot(driver, "HU3_Opciones_Requeridas_Error");
        }

        [Test]
        [Category("HU3_PruebaNegativa")]
        public void AgregarProductoConCantidadCero()
        {
            // Arrange
            productPage.GoToHomePage();
            productPage.SearchProduct("MacBook");
            productPage.ClickOnProduct("MacBook");
            Thread.Sleep(1000);

            // Act
            productPage.SetQuantity(0);
            productPage.ClickAddToCart();
            Thread.Sleep(1000);

            // Assert - El sistema puede rechazar o ignorar cantidad 0
            // Verificamos que no se agregó exitosamente o muestra error
            bool hasError = productPage.IsErrorMessageDisplayed();
            bool notAdded = !productPage.GetSuccessMessage().Contains("Success");

            Assert.That(hasError || notAdded, Is.True,
                " El sistema debería rechazar cantidad 0");

            ScreenshotHelper.TakeScreenshot(driver, "HU3_Cantidad_Cero");
        }

        [Test]
        [Category("HU3_PruebaNegativa")]
        public void AgregarProductoConCantidadNegativa()
        {
            // Arrange
            productPage.GoToHomePage();
            productPage.SearchProduct("iPhone");
            productPage.ClickOnProduct("iPhone");
            Thread.Sleep(1000);

            // Act
            productPage.SetQuantity(-1);
            productPage.ClickAddToCart();
            Thread.Sleep(1000);

            // Assert
            bool hasError = productPage.IsErrorMessageDisplayed();
            bool notAdded = !productPage.GetSuccessMessage().Contains("Success");

            Assert.That(hasError || notAdded, Is.True,
                " El sistema debería rechazar cantidad negativa");

            ScreenshotHelper.TakeScreenshot(driver, "HU3_Cantidad_Negativa");
        }

        // ========================================
        // PRUEBA DE LÍMITES
        // ========================================

        [Test]
        [Category("HU3_PruebaLimites")]
        public void AgregarProductoCantidad_1()
        {
            // Arrange
            productPage.GoToHomePage();
            productPage.SearchProduct("MacBook");
            productPage.ClickOnProduct("MacBook");
            Thread.Sleep(1000);

            // Act
            productPage.SetQuantity(1);
            productPage.ClickAddToCart();
            Thread.Sleep(2000);

            // Assert
            Assert.That(productPage.IsSuccessMessageDisplayed(), Is.True,
                " No se pudo agregar cantidad 1");
            Assert.That(productPage.GetCartItemCount(), Is.EqualTo(1),
                " El contador no muestra 1 item");

            ScreenshotHelper.TakeScreenshot(driver, "HU3_Cantidad_1");
        }

        [Test]
        [Category("HU3_PruebaLimites")]
        public void AgregarProductoCantidad_10()
        {
            // Arrange
            productPage.GoToHomePage();
            productPage.SearchProduct("MacBook");
            productPage.ClickOnProduct("MacBook");
            Thread.Sleep(1000);

            // Act
            productPage.SetQuantity(10);
            productPage.ClickAddToCart();
            Thread.Sleep(2000);

            // Assert
            Assert.That(productPage.IsSuccessMessageDisplayed(), Is.True,
                " No se pudo agregar cantidad 10");

            ScreenshotHelper.TakeScreenshot(driver, "HU3_Cantidad_10");
        }

        [Test]
        [Category("HU3_PruebaLimites")]
        public void AgregarProductoCantidad_99()
        {
            // Arrange
            productPage.GoToHomePage();
            productPage.SearchProduct("iPhone");
            productPage.ClickOnProduct("iPhone");
            Thread.Sleep(1000);

            // Act
            productPage.SetQuantity(99);
            productPage.ClickAddToCart();
            Thread.Sleep(2000);

            // Assert - Puede ser exitoso o rechazado dependiendo del stock
            bool isSuccess = productPage.IsSuccessMessageDisplayed();
            bool isError = productPage.IsErrorMessageDisplayed();

            Assert.That(isSuccess || isError, Is.True,
                " El sistema debe responder (éxito o error) a cantidad 99");

            ScreenshotHelper.TakeScreenshot(driver, "HU3_Cantidad_99");
        }

        [Test]
        [Category("HU3_PruebaLimites")]
        public void AgregarProductoCantidad_999()
        {
            // Arrange
            productPage.GoToHomePage();
            productPage.SearchProduct("MacBook");
            productPage.ClickOnProduct("MacBook");
            Thread.Sleep(1000);

            // Act
            productPage.SetQuantity(999);
            productPage.ClickAddToCart();
            Thread.Sleep(2000);

            // Assert - Probablemente será rechazado por exceder stock
            bool isSuccess = productPage.IsSuccessMessageDisplayed();
            bool isError = productPage.IsErrorMessageDisplayed();

            Assert.That(isSuccess || isError, Is.True,
                " El sistema debe responder a cantidad 999");

            ScreenshotHelper.TakeScreenshot(driver, "HU3_Cantidad_999");
        }

        [Test]
        [Category("HU3_PruebaLimites")]
        public void AgregarMismoProductoDosVeces_VerificarActualizacionCantidad()
        {
            // Arrange
            productPage.GoToHomePage();
            productPage.SearchProduct("iPhone");
            productPage.ClickOnProduct("iPhone");
            Thread.Sleep(1000);

            // Act - Agregar primera vez
            productPage.ClickAddToCart();
            Thread.Sleep(2000);

            // Agregar segunda vez
            productPage.GoToHomePage();
            productPage.SearchProduct("iPhone");
            productPage.ClickOnProduct("iPhone");
            Thread.Sleep(1000);
            productPage.ClickAddToCart();
            Thread.Sleep(2000);

            // Assert
            Assert.That(productPage.IsSuccessMessageDisplayed(), Is.True,
                " No se mostró mensaje de éxito en la segunda adición");

            // El carrito debería actualizar la cantidad, no duplicar el producto
            int itemCount = productPage.GetCartItemCount();
            Assert.That(itemCount, Is.EqualTo(2),
                " El carrito debería tener 2 items (cantidad actualizada)");

            ScreenshotHelper.TakeScreenshot(driver, "HU3_Mismo_Producto_Dos_Veces");
        }

        [Test]
        [Category("HU3_PruebaLimites")]
        public void IntentarAgregarCantidadTexto()
        {
            // Arrange
            productPage.GoToHomePage();
            productPage.SearchProduct("MacBook");
            productPage.ClickOnProduct("MacBook");
            Thread.Sleep(1000);

            // Act - Intentar establecer texto en lugar de número
            try
            {
                var qtyInput = driver.FindElement(By.Id("input-quantity"));
                qtyInput.Clear();
                qtyInput.SendKeys("abc");
                productPage.ClickAddToCart();
                Thread.Sleep(1000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error esperado con texto: {ex.Message}");
            }

            // Assert - El sistema debe manejar este caso sin crashear
            Assert.DoesNotThrow(() => productPage.IsErrorMessageDisplayed(),
                " El sistema crasheó con texto en cantidad");

            ScreenshotHelper.TakeScreenshot(driver, "HU3_Cantidad_Texto");
        }
    }
}