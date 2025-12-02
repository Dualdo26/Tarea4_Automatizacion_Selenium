using NUnit.Framework;
using OpenQA.Selenium;
using Tarea4SeleniumAwesomeQA.Pages;
using Tarea4SeleniumAwesomeQA.Utils;

namespace Tarea4SeleniumAwesomeQA.Tests
{
    [TestFixture]
    public class Hu2 
    {
        private IWebDriver driver;
        private SearchPage searchPage;

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.GetDriver();
            searchPage = new SearchPage(driver);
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
        [Category("HU2_CaminoFeliz")]
        public void BuscarProductoExistente_iPhone()
        {
            // Arrange
            searchPage.GoToHomePage();

            // Act
            searchPage.SearchProduct("iPhone");

            // Assert
            Assert.That(searchPage.AreResultsDisplayed(), Is.True, " No se mostraron resultados de búsqueda");
            Assert.That(searchPage.IsProductInResults("iPhone"), Is.True, " El producto iPhone no está en los resultados");
            Assert.That(searchPage.HasAddToCartButtons(), Is.True, " No se encontraron botones 'Add to Cart'");

            ScreenshotHelper.TakeScreenshot(driver, "HU2_Buscar_iPhone_Exito");
        }

        [Test]
        [Category("HU2_CaminoFeliz")]
        public void VerDetallesDeProducto_iPhone()
        {
            // Arrange
            searchPage.GoToHomePage();
            searchPage.SearchProduct("iPhone");

            // Act
            searchPage.ClickOnProduct("iPhone");

            // Assert
            Assert.That(searchPage.IsProductDetailPageDisplayed(), Is.True, " No se mostró la página de detalles");
            Assert.That(searchPage.GetProductDetailTitle(), Does.Contain("iPhone"), "❌ El título no contiene 'iPhone'");
            Assert.That(searchPage.GetProductDetailPrice(), Is.Not.Empty, " No se mostró el precio del producto");
            Assert.That(searchPage.IsProductDescriptionDisplayed(), Is.True, " No se mostró la descripción del producto");

            ScreenshotHelper.TakeScreenshot(driver, "HU2_Detalles_iPhone");
        }

        [Test]
        [Category("HU2_CaminoFeliz")]
        public void NavegarPorCategoria_Laptops()
        {
            // Arrange
            searchPage.GoToHomePage();

            // Act
            searchPage.NavigateToCategory("laptops");

            // Assert
            Assert.That(searchPage.AreResultsDisplayed(), Is.True, "❌ No se mostraron productos en la categoría Laptops");
            Assert.That(searchPage.GetResultsCount(), Is.GreaterThan(0), "❌ No hay productos en la categoría");

            ScreenshotHelper.TakeScreenshot(driver, "HU2_Categoria_Laptops");
        }

        [Test]
        [Category("HU2_CaminoFeliz")]
        public void BuscarProducto_MacBook()
        {
            // Arrange
            searchPage.GoToHomePage();

            // Act
            searchPage.SearchProduct("MacBook");

            // Assert
            Assert.That(searchPage.AreResultsDisplayed(), Is.True, "❌ No se mostraron resultados de búsqueda");
            Assert.That(searchPage.IsProductInResults("MacBook"), Is.True, "❌ El producto MacBook no está en los resultados");

            ScreenshotHelper.TakeScreenshot(driver, "HU2_Buscar_MacBook_Exito");
        }

        // ========================================
        // PRUEBA NEGATIVA
        // ========================================

        [Test]
        [Category("HU2_PruebaNegativa")]
        public void BuscarProductoInexistente()
        {
            // Arrange
            searchPage.GoToHomePage();

            // Act
            searchPage.SearchProduct("ProductoXYZ123NoExiste");

            // Assert
            Assert.That(searchPage.IsNoResultsMessageDisplayed(), Is.True, "❌ No se mostró el mensaje de 'sin resultados'");
            Assert.That(searchPage.GetNoResultsMessage(), Does.Contain("There is no product that matches the search criteria"),
                "❌ El mensaje de error no es el esperado");

            ScreenshotHelper.TakeScreenshot(driver, "HU2_Producto_Inexistente");
        }

        [Test]
        [Category("HU2_PruebaNegativa")]
        public void BuscarConCampoVacio()
        {
            // Arrange
            searchPage.GoToHomePage();

            // Act
            searchPage.SearchProduct("   "); // Solo espacios

            // Assert
            Assert.That(searchPage.IsNoResultsMessageDisplayed(), Is.True, "❌ Debería mostrar mensaje de sin resultados");

            ScreenshotHelper.TakeScreenshot(driver, "HU2_Busqueda_Campo_Vacio");
        }

        [Test]
        [Category("HU2_PruebaNegativa")]
        public void BuscarSinEscribirNada()
        {
            // Arrange
            searchPage.GoToHomePage();

            // Act
            searchPage.SearchProduct("");

            // Assert
            Assert.That(searchPage.IsNoResultsMessageDisplayed(), Is.True, "❌ Debería mostrar mensaje de sin resultados");

            ScreenshotHelper.TakeScreenshot(driver, "HU2_Busqueda_Sin_Texto");
        }

        // ========================================
        // PRUEBA DE LÍMITES
        // ========================================

        [Test, Order (1)]
        [Category("HU2_PruebaLimites")]
        public void BuscarConUnCaracter()
        {
            // Arrange
            searchPage.GoToHomePage();

            // Act
            searchPage.SearchProduct("M");

            // Assert - Puede o no haber resultados, pero no debe crashear
            Assert.DoesNotThrow(() => searchPage.AreResultsDisplayed(), "❌ La búsqueda con 1 carácter provocó un error");

            ScreenshotHelper.TakeScreenshot(driver, "HU2_Busqueda_Un_Caracter");
        }

        [Test, Order(2)]
        [Category("HU2_PruebaLimites")]
        public void BuscarCon100Caracteres()
        {
            // Arrange
            searchPage.GoToHomePage();
            string longSearch = new string('A', 100);

            // Act
            searchPage.SearchProduct(longSearch);

            // Assert
            Assert.DoesNotThrow(() => searchPage.IsNoResultsMessageDisplayed(), "❌ La búsqueda con 100 caracteres provocó un error");

            ScreenshotHelper.TakeScreenshot(driver, "HU2_Busqueda_100_Caracteres");
        }

        [Test, Order(3)]
        [Category("HU2_PruebaLimites")]
        public void BuscarConCaracteresEspeciales()
        {
            // Arrange
            searchPage.GoToHomePage();

            // Act
            searchPage.SearchProduct("@#$%^&*");

            // Assert
            Assert.DoesNotThrow(() => searchPage.IsNoResultsMessageDisplayed(), "❌ La búsqueda con caracteres especiales provocó un error");

            ScreenshotHelper.TakeScreenshot(driver, "HU2_Caracteres_Especiales");
        }

        [Test, Order(4)]
        [Category("HU2_PruebaLimites")]
        public void BuscarConSQLInjection()
        {
            // Arrange
            searchPage.GoToHomePage();

            // Act
            searchPage.SearchProduct("' OR '1'='1");

            // Assert - No debe crashear ni retornar todos los productos
            Assert.DoesNotThrow(() => searchPage.IsNoResultsMessageDisplayed(), "❌ La búsqueda con SQL injection provocó un error");

            ScreenshotHelper.TakeScreenshot(driver, "HU2_SQL_Injection");
        }

        [Test, Order(5)]
        [Category("HU2_PruebaLimites")]
        public void BuscarConComillas()
        {
            // Arrange
            searchPage.GoToHomePage();

            // Act
            searchPage.SearchProduct("\"test\" 'test'");

            // Assert
            Assert.DoesNotThrow(() => searchPage.AreResultsDisplayed(), "❌ La búsqueda con comillas provocó un error");

            ScreenshotHelper.TakeScreenshot(driver, "HU2_Comillas");
        }
    }
}