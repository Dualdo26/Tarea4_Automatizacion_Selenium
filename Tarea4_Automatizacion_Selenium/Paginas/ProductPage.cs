using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace Tarea4SeleniumAwesomeQA.Pages
{
    public class ProductPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        // Locators - Barra de búsqueda (para buscar productos)
        private By searchInput = By.Name("search");
        private By searchButton = By.XPath("//button[@class='btn btn-default btn-lg']");

        // Locators - Resultados de búsqueda
        private By productLinks = By.XPath("//div[@class='product-thumb']//h4/a");
        private By addToCartButtonsInList = By.XPath("//button[@type='button' and contains(., 'Add to Cart')]");

        // Locators - Página de producto individual
        private By productTitle = By.XPath("//div[@id='content']//h1");
        private By productPrice = By.XPath("//div[@id='content']//h2");
        private By quantityInput = By.Id("input-quantity");
        private By addToCartButton = By.Id("button-cart");

        // Locators - Opciones de producto (para productos que requieren selección)
        private By productOptions = By.XPath("//div[@id='product']//select | //div[@id='product']//input[@type='radio']");
        private By requiredOptionsError = By.XPath("//div[contains(@class, 'text-danger') or contains(text(), 'Required')]");

        // Locators - Mensajes de éxito/error
        private By successAlert = By.XPath("//div[contains(@class, 'alert-success')]");
        private By errorAlert = By.XPath("//div[contains(@class, 'alert-danger')]");

        // Locators - Carrito (header)
        private By cartButton = By.Id("cart");
        private By cartTotal = By.Id("cart-total");
        private By cartDropdown = By.XPath("//ul[@class='dropdown-menu pull-right']");
        private By cartItemsInDropdown = By.XPath("//ul[@class='dropdown-menu pull-right']//tr");
        private By viewCartButton = By.XPath("//strong[contains(., 'View Cart')]/parent::a");
        private By checkoutButton = By.XPath("//strong[contains(., 'Checkout')]/parent::a");

        public ProductPage(IWebDriver driver)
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

        public void ClickOnProduct(string productName)
        {
            try
            {
                wait.Until(drv => drv.FindElements(productLinks).Count > 0);
                var products = driver.FindElements(productLinks);
                var product = products.FirstOrDefault(p => p.Text.Contains(productName, StringComparison.OrdinalIgnoreCase));
                product?.Click();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al hacer clic en el producto: {ex.Message}");
            }
        }

        public void AddToCartFromList(int index = 0)
        {
            try
            {
                var buttons = driver.FindElements(addToCartButtonsInList);
                if (buttons.Count > index)
                {
                    buttons[index].Click();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al agregar desde lista: {ex.Message}");
            }
        }

        public void SetQuantity(int quantity)
        {
            try
            {
                var qtyInput = driver.FindElement(quantityInput);
                qtyInput.Clear();
                qtyInput.SendKeys(quantity.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al establecer cantidad: {ex.Message}");
            }
        }

        public void ClickAddToCart()
        {
            try
            {
                driver.FindElement(addToCartButton).Click();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al hacer clic en Add to Cart: {ex.Message}");
            }
        }

        public bool IsSuccessMessageDisplayed()
        {
            try
            {
                var element = wait.Until(drv => drv.FindElement(successAlert));
                return element.Displayed;
            }
            catch
            {
                return false;
            }
        }

        public string GetSuccessMessage()
        {
            try
            {
                return driver.FindElement(successAlert).Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        public bool IsErrorMessageDisplayed()
        {
            try
            {
                var element = wait.Until(drv => drv.FindElement(errorAlert));
                return element.Displayed;
            }
            catch
            {
                return false;
            }
        }

        public bool IsRequiredOptionErrorDisplayed()
        {
            try
            {
                var element = wait.Until(drv => drv.FindElement(requiredOptionsError));
                return element.Displayed;
            }
            catch
            {
                return false;
            }
        }

        public string GetCartTotal()
        {
            try
            {
                return driver.FindElement(cartTotal).Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        public void OpenCartDropdown()
        {
            try
            {
                driver.FindElement(cartButton).Click();
                wait.Until(drv => drv.FindElement(cartDropdown).Displayed);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al abrir dropdown del carrito: {ex.Message}");
            }
        }

        public bool IsCartDropdownDisplayed()
        {
            try
            {
                return driver.FindElement(cartDropdown).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public int GetCartItemCount()
        {
            try
            {
                var cartText = driver.FindElement(cartTotal).Text;
                // Formato esperado: "1 item(s) - $602.00"
                var itemText = cartText.Split('-')[0].Trim();
                var numberText = new string(itemText.Where(char.IsDigit).ToArray());
                return int.Parse(numberText);
            }
            catch
            {
                return 0;
            }
        }

        public bool IsProductInCart(string productName)
        {
            try
            {
                OpenCartDropdown();
                var items = driver.FindElements(cartItemsInDropdown);
                return items.Any(item => item.Text.Contains(productName, StringComparison.OrdinalIgnoreCase));
            }
            catch
            {
                return false;
            }
        }

        public bool AreViewCartAndCheckoutButtonsVisible()
        {
            try
            {
                OpenCartDropdown();
                return driver.FindElement(viewCartButton).Displayed &&
                       driver.FindElement(checkoutButton).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public string GetProductTitle()
        {
            try
            {
                return driver.FindElement(productTitle).Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        public string GetProductPrice()
        {
            try
            {
                return driver.FindElement(productPrice).Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        public bool HasProductOptions()
        {
            try
            {
                return driver.FindElements(productOptions).Count > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}