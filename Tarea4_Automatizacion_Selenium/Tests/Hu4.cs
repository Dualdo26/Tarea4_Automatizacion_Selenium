using System.Threading;
using NUnit.Framework;
using OpenQA.Selenium;
using Tarea4SeleniumAwesomeQA.Pages;
using Tarea4SeleniumAwesomeQA.Utils;

namespace Tarea4SeleniumAwesomeQA.Tests
{
    [TestFixture]
    public class Hu4 
    {
        private IWebDriver driver;
        private CartPage cartPage;

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.GetDriver();
            cartPage = new CartPage(driver);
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
        [Category("HU4_CaminoFeliz")]
        public void VisualizarCarritoConProductos()
        {
            // Arrange - Agregar producto al carrito
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("MacBook", 1);

            // Act
            cartPage.ClickViewCart();

            // Assert
            Assert.That(cartPage.IsCartTableDisplayed(), Is.True,
                " No se mostró la tabla del carrito");
            Assert.That(cartPage.GetProductCount(), Is.GreaterThan(0),
                " No hay productos en el carrito");
            Assert.That(cartPage.IsProductInCart("MacBook"), Is.True,
                " El producto MacBook no está en el carrito");
            Assert.That(cartPage.AreProductImagesDisplayed(), Is.True,
                " No se muestran imágenes de productos");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Visualizar_Carrito");
        }

        [Test]
        [Category("HU4_CaminoFeliz")]
        public void ModificarCantidadYActualizar()
        {
            // Arrange - Agregar MacBook con cantidad 1
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("MacBook", 1);
            cartPage.ClickViewCart();
            Thread.Sleep(1000);

            // Obtener precio unitario
            string unitPriceText = cartPage.GetUnitPrice(0);
            decimal unitPrice = cartPage.ExtractPriceValue(unitPriceText);

            // Act - Modificar cantidad a 3
            cartPage.UpdateQuantity(0, 3);
            cartPage.ClickUpdateButton(0);
            Thread.Sleep(2000);

            // Assert
            int newQuantity = cartPage.GetQuantity(0);
            Assert.That(newQuantity, Is.EqualTo(3),
                " La cantidad no se actualizó a 3");

            // Verificar que el total se actualizó correctamente
            string totalText = cartPage.GetProductTotal(0);
            decimal actualTotal = cartPage.ExtractPriceValue(totalText);
            decimal expectedTotal = cartPage.CalculateExpectedTotal(unitPrice, 3);

            Assert.That(actualTotal, Is.EqualTo(expectedTotal).Within(0.01m),
                $" El total no es correcto. Esperado: ${expectedTotal}, Actual: ${actualTotal}");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Actualizar_Cantidad");
        }

        [Test]
        [Category("HU4_CaminoFeliz")]
        public void VerificarSubtotalYTotalGeneral()
        {
            // Arrange
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("MacBook", 2);
            cartPage.ClickViewCart();
            Thread.Sleep(1000);

            // Act
            string subtotal = cartPage.GetSubtotal();
            string total = cartPage.GetTotal();

            // Assert
            Assert.That(subtotal, Is.Not.Empty, " No se mostró el subtotal");
            Assert.That(total, Is.Not.Empty, " No se mostró el total");
            Assert.That(subtotal, Does.Contain("$"), " El subtotal no tiene formato de precio");
            Assert.That(total, Does.Contain("$"), " El total no tiene formato de precio");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Subtotal_Total");
        }

        [Test]
        [Category("HU4_CaminoFeliz")]
        public void VerificarBotonesContinueShoppingYCheckout()
        {
            // Arrange
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("iPhone", 1);
            cartPage.ClickViewCart();

            // Act & Assert
            Assert.That(cartPage.IsContinueShoppingButtonDisplayed(), Is.True,
                " No se mostró el botón Continue Shopping");
            Assert.That(cartPage.IsCheckoutButtonDisplayed(), Is.True,
                " No se mostró el botón Checkout");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Botones_Navegacion");
        }

        // ========================================
        // PRUEBA NEGATIVA
        // ========================================

        [Test]
        [Category("HU4_PruebaNegativa")]
        public void ActualizarConCantidadCero_DeberiaBorrarProducto()
        {
            // Arrange
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("MacBook", 1);
            cartPage.ClickViewCart();
            Thread.Sleep(1000);

            // Act
            cartPage.UpdateQuantity(0, 0);
            cartPage.ClickUpdateButton(0);
            Thread.Sleep(2000);

            // Assert - El producto debería eliminarse
            bool isEmptyOrRemoved = cartPage.IsEmptyCartMessageDisplayed() ||
                                     !cartPage.IsProductInCart("MacBook");

            Assert.That(isEmptyOrRemoved, Is.True,
                " El producto no se eliminó al actualizar a cantidad 0");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Actualizar_Cero");
        }

        [Test]
        [Category("HU4_PruebaNegativa")]
        public void EliminarProductoConBotonRemove()
        {
            // Arrange
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("iPhone", 1);
            cartPage.ClickViewCart();
            Thread.Sleep(1000);

            // Act
            cartPage.ClickRemoveButton(0);
            Thread.Sleep(2000);

            // Assert
            Assert.That(cartPage.IsEmptyCartMessageDisplayed(), Is.True,
                " No se mostró el mensaje 'Your shopping cart is empty!'");
            Assert.That(cartPage.GetEmptyCartMessage(), Does.Contain("empty"),
                " El mensaje de carrito vacío no es correcto");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Eliminar_Producto");
        }

        [Test]
        [Category("HU4_PruebaNegativa")]
        public void EliminarTodosLosProductos_VerificarCarritoVacio()
        {
            // Arrange - Agregar 2 productos
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("MacBook", 1);
            cartPage.SearchAndAddProduct("iPhone", 1);
            cartPage.ClickViewCart();
            Thread.Sleep(1000);

            int initialCount = cartPage.GetProductCount();

            // Act - Eliminar todos los productos
            for (int i = 0; i < initialCount; i++)
            {
                cartPage.ClickRemoveButton(0); // Siempre eliminar el primero
                Thread.Sleep(1000);
            }

            // Assert
            Assert.That(cartPage.IsEmptyCartMessageDisplayed(), Is.True,
                " No se mostró el mensaje de carrito vacío después de eliminar todos los productos");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Eliminar_Todos");
        }

        // ========================================
        // PRUEBA DE LÍMITES
        // ========================================

        [Test]
        [Category("HU4_PruebaLimites")]
        public void ActualizarCantidadA_1_MinimoValido()
        {
            // Arrange
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("MacBook", 5);
            cartPage.ClickViewCart();
            Thread.Sleep(1000);

            // Act
            cartPage.UpdateQuantity(0, 1);
            cartPage.ClickUpdateButton(0);
            Thread.Sleep(2000);

            // Assert
            Assert.That(cartPage.GetQuantity(0), Is.EqualTo(1),
                " No se pudo actualizar a cantidad 1 (mínimo válido)");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Cantidad_1");
        }

        [Test]
        [Category("HU4_PruebaLimites")]
        public void ActualizarCantidadA_50()
        {
            // Arrange
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("iPhone", 1);
            cartPage.ClickViewCart();
            Thread.Sleep(1000);

            // Act
            cartPage.UpdateQuantity(0, 50);
            cartPage.ClickUpdateButton(0);
            Thread.Sleep(2000);

            // Assert - Puede ser exitoso o rechazado según stock
            int quantity = cartPage.GetQuantity(0);
            Assert.That(quantity, Is.GreaterThan(0),
                " El sistema no manejó correctamente la actualización a 50");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Cantidad_50");
        }

        [Test]
        [Category("HU4_PruebaLimites")]
        public void ActualizarCantidadA_999()
        {
            // Arrange
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("MacBook", 1);
            cartPage.ClickViewCart();
            Thread.Sleep(1000);

            // Act
            cartPage.UpdateQuantity(0, 999);
            cartPage.ClickUpdateButton(0);
            Thread.Sleep(2000);

            // Assert - El sistema debe responder (aceptar o rechazar)
            Assert.DoesNotThrow(() => cartPage.GetQuantity(0),
                " El sistema crasheó al intentar actualizar a 999");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Cantidad_999");
        }

        [Test]
        [Category("HU4_PruebaLimites")]
        public void IntentarActualizarConCantidadNegativa()
        {
            // Arrange
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("iPhone", 1);
            cartPage.ClickViewCart();
            Thread.Sleep(1000);

            // Act
            cartPage.UpdateQuantity(0, -5);
            cartPage.ClickUpdateButton(0);
            Thread.Sleep(2000);

            // Assert - No debe permitir cantidad negativa
            int quantity = cartPage.GetQuantity(0);
            Assert.That(quantity, Is.GreaterThanOrEqualTo(0),
                " El sistema permitió cantidad negativa");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Cantidad_Negativa");
        }

        [Test]
        [Category("HU4_PruebaLimites")]
        public void IntentarActualizarConTexto()
        {
            // Arrange
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("MacBook", 1);
            cartPage.ClickViewCart();
            Thread.Sleep(1000);

            // Act - Intentar poner texto
            try
            {
                var qtyInputs = driver.FindElements(By.XPath("//input[@name='quantity[]' or contains(@name, 'quantity')]"));
                if (qtyInputs.Count > 0)
                {
                    qtyInputs[0].Clear();
                    qtyInputs[0].SendKeys("abc");
                    cartPage.ClickUpdateButton(0);
                    Thread.Sleep(2000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error esperado: {ex.Message}");
            }

            // Assert - El sistema debe manejar este caso sin crashear
            Assert.DoesNotThrow(() => cartPage.GetQuantity(0),
                " El sistema crasheó con texto en cantidad");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Cantidad_Texto");
        }

        [Test]
        [Category("HU4_PruebaLimites")]
        public void IntentarActualizarConCaracteresEspeciales()
        {
            // Arrange
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("iPhone", 1);
            cartPage.ClickViewCart();
            Thread.Sleep(1000);

            // Act
            try
            {
                var qtyInputs = driver.FindElements(By.XPath("//input[@name='quantity[]' or contains(@name, 'quantity')]"));
                if (qtyInputs.Count > 0)
                {
                    qtyInputs[0].Clear();
                    qtyInputs[0].SendKeys("!@#$");
                    cartPage.ClickUpdateButton(0);
                    Thread.Sleep(2000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error esperado: {ex.Message}");
            }

            // Assert
            Assert.DoesNotThrow(() => cartPage.IsCartTableDisplayed(),
                " El sistema crasheó con caracteres especiales");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Caracteres_Especiales");
        }

        [Test]
        [Category("HU4_PruebaLimites")]
        public void VerificarCalculoTotales_MultiplesProductos()
        {
            // Arrange - Agregar 2 productos diferentes
            cartPage.GoToHomePage();
            cartPage.SearchAndAddProduct("MacBook", 2);
            cartPage.SearchAndAddProduct("iPhone", 3);
            cartPage.ClickViewCart();
            Thread.Sleep(1000);

            // Act
            string subtotal = cartPage.GetSubtotal();
            string total = cartPage.GetTotal();

            // Assert
            Assert.That(subtotal, Is.Not.Empty, "❌ No se calculó el subtotal");
            Assert.That(total, Is.Not.Empty, "❌ No se calculó el total");
            Assert.That(cartPage.GetProductCount(), Is.EqualTo(2),
                " El carrito no tiene los 2 productos");

            ScreenshotHelper.TakeScreenshot(driver, "HU4_Multiples_Productos");
        }
    }
}