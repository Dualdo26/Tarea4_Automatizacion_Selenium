using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Tarea4SeleniumAwesomeQA.Pages
{
    public class SearchPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        // Locators - Barra de búsqueda (header)
        private By searchInput = By.Name("search");
        private By searchButton = By.XPath("//button[@class='btn btn-default btn-lg']");

        // Locators - Resultados de búsqueda
        private By searchResults = By.XPath("//div[@class='product-thumb']");
        private By productNames = By.XPath("//div[@class='product-thumb']//h4/a");
        private By productPrices = By.XPath("//div[@class='product-thumb']//p[@class='price']");
        private By addToCartButtons = By.XPath("//button[@type='button' and contains(., 'Add to Cart')]");
        private By noResultsMessage = By.XPath("//p[contains(text(), 'There is no product that matches the search criteria')]");

        // Locators - Página de detalles del producto
        private By productDetailTitle = By.XPath("//div[@id='content']//h1");
        private By productDetailPrice = By.XPath("//div[@id='content']//h2");
        private By productAvailability = By.XPath("//li[contains(text(), 'Availability:')]");
        private By productDescription = By.XPath("//div[@id='tab-description']");

        // Locators - Navegación por categorías
        private By laptopsCategory = By.XPath("//a[contains(text(), 'Laptops & Notebooks')]");
        private By showAllLaptops = By.XPath("//a[contains(text(), 'Show All Laptops & Notebooks')]");
        private By desktopsCategory = By.XPath("//a[contains(text(), 'Desktops')]");
        private By componentsCategory = By.XPath("//a[contains(text(), 'Components')]");

        public SearchPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void GoToHomePage()
        {
            driver.Navigate().GoToUrl("https://awesomeqa.com/ui/index.php?route=common/home");
        }

        public void SearchProduct(string productName)
        {
            wait.Until(drv => drv.FindElement(searchInput)).Clear();
            driver.FindElement(searchInput).SendKeys(productName);
            driver.FindElement(searchButton).Click();
        }

        public bool AreResultsDisplayed()
        {
            try
            {
                wait.Until(drv => drv.FindElements(searchResults).Count > 0);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public int GetResultsCount()
        {
            try
            {
                return driver.FindElements(searchResults).Count;
            }
            catch
            {
                return 0;
            }
        }

        public bool IsProductInResults(string productName)
        {
            try
            {
                var products = driver.FindElements(productNames);
                return products.Any(p => p.Text.Contains(productName, StringComparison.OrdinalIgnoreCase));
            }
            catch
            {
                return false;
            }
        }

        public void ClickOnProduct(string productName)
        {
            try
            {
                var products = driver.FindElements(productNames);
                var product = products.FirstOrDefault(p => p.Text.Contains(productName, StringComparison.OrdinalIgnoreCase));
                product?.Click();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al hacer clic en el producto: {ex.Message}");
            }
        }

        public bool IsNoResultsMessageDisplayed()
        {
            try
            {
                var element = wait.Until(drv => drv.FindElement(noResultsMessage));
                return element.Displayed;
            }
            catch
            {
                return false;
            }
        }

        public string GetNoResultsMessage()
        {
            try
            {
                return driver.FindElement(noResultsMessage).Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        // Métodos para página de detalles del producto
        public bool IsProductDetailPageDisplayed()
        {
            try
            {
                var element = wait.Until(drv => drv.FindElement(productDetailTitle));
                return element.Displayed;
            }
            catch
            {
                return false;
            }
        }

        public string GetProductDetailTitle()
        {
            try
            {
                return driver.FindElement(productDetailTitle).Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        public string GetProductDetailPrice()
        {
            try
            {
                return driver.FindElement(productDetailPrice).Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        public bool IsProductDescriptionDisplayed()
        {
            try
            {
                return driver.FindElement(productDescription).Displayed;
            }
            catch
            {
                return false;
            }
        }

        // Métodos para navegación por categorías
        public void NavigateToCategory(string categoryName)
        {
            try
            {
                switch (categoryName.ToLower())
                {
                    case "laptops":
                        driver.FindElement(laptopsCategory).Click();
                        wait.Until(drv => drv.FindElement(showAllLaptops)).Click();
                        break;
                    case "desktops":
                        driver.FindElement(desktopsCategory).Click();
                        break;
                    case "components":
                        driver.FindElement(componentsCategory).Click();
                        break;
                    default:
                        Console.WriteLine($" Categoría no reconocida: {categoryName}");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al navegar a categoría: {ex.Message}");
            }
        }

        public bool HasAddToCartButtons()
        {
            try
            {
                return driver.FindElements(addToCartButtons).Count > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}