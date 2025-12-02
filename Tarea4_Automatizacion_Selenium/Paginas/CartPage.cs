using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace Tarea4SeleniumAwesomeQA.Pages
{
    public class CartPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        // Locators - Navegación al carrito
        private By cartButton = By.Id("cart");
        private By cartTotal = By.Id("cart-total");
        private By viewCartLink = By.XPath("//a[contains(@href, 'checkout/cart')]");

        // Locators - Búsqueda de productos (para agregar al carrito primero)
        private By searchInput = By.Name("search");
        private By searchButton = By.XPath("//button[@class='btn btn-default btn-lg']");
        private By productLinks = By.XPath("//div[@class='product-thumb']//h4/a");
        private By addToCartButtonProduct = By.Id("button-cart");

        // Locators - Tabla del carrito
        private By cartTable = By.XPath("//div[@class='table-responsive']//table");
        private By cartRows = By.XPath("//div[@class='table-responsive']//tbody/tr");
        private By productImages = By.XPath("//tbody/tr//img");
        private By productNames = By.XPath("//tbody/tr/td[@class='text-left'][1]//a");
        private By productModels = By.XPath("//tbody/tr/td[@class='text-left'][2]");
        private By quantityInputs = By.XPath("//input[@name='quantity[]' or contains(@name, 'quantity')]");
        private By unitPrices = By.XPath("//tbody/tr/td[@class='text-right'][1]");
        private By totalPrices = By.XPath("//tbody/tr/td[@class='text-right'][2]");

        // Locators - Botones de acción en el carrito
        private By updateButtons = By.XPath("//button[@data-original-title='Update' or @title='Update']");
        private By removeButtons = By.XPath("//button[@data-original-title='Remove' or @title='Remove']");

        // Locators - Totales
        private By subtotalRow = By.XPath("//tr[contains(., 'Sub-Total')]//td[@class='text-right']");
        private By totalRow = By.XPath("//tr[contains(., 'Total')]//td[@class='text-right']");

        // Locators - Botones de navegación
        private By continueShoppingButton = By.XPath("//a[contains(text(), 'Continue Shopping')]");
        private By checkoutButton = By.XPath("//a[contains(text(), 'Checkout')]");

        // Locators - Mensajes
        private By emptyCartMessage = By.XPath("//p[contains(text(), 'Your shopping cart is empty')]");
        private By successMessage = By.XPath("//div[contains(@class, 'alert-success')]");

        public CartPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void GoToHomePage()
        {
            driver.Navigate().GoToUrl("https://awesomeqa.com/ui/index.php?route=common/home");
        }

        public void GoToCartPage()
        {
            driver.Navigate().GoToUrl("https://awesomeqa.com/ui/index.php?route=checkout/cart");
        }

        // Métodos para agregar productos al carrito (helper para tests)
        public void SearchAndAddProduct(string productName, int quantity = 1)
        {
            try
            {
                // Buscar producto
                wait.Until(drv => drv.FindElement(searchInput)).Clear();
                driver.FindElement(searchInput).SendKeys(productName);
                driver.FindElement(searchButton).Click();

                // Hacer clic en el producto
                wait.Until(drv => drv.FindElements(productLinks).Count > 0);
                var products = driver.FindElements(productLinks);
                var product = products.FirstOrDefault(p => p.Text.Contains(productName, StringComparison.OrdinalIgnoreCase));
                product?.Click();

                // Establecer cantidad y agregar al carrito
                System.Threading.Thread.Sleep(1000);
                if (quantity != 1)
                {
                    var qtyInput = driver.FindElement(By.Id("input-quantity"));
                    qtyInput.Clear();
                    qtyInput.SendKeys(quantity.ToString());
                }
                driver.FindElement(addToCartButtonProduct).Click();
                System.Threading.Thread.Sleep(2000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al agregar producto: {ex.Message}");
            }
        }

        public void OpenCartDropdown()
        {
            try
            {
                driver.FindElement(cartButton).Click();
                System.Threading.Thread.Sleep(1000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al abrir dropdown: {ex.Message}");
            }
        }

        public void ClickViewCart()
        {
            try
            {
                OpenCartDropdown();
                wait.Until(drv => drv.FindElement(viewCartLink)).Click();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al hacer clic en View Cart: {ex.Message}");
            }
        }

        // Métodos para verificar elementos de la tabla
        public bool IsCartTableDisplayed()
        {
            try
            {
                return driver.FindElement(cartTable).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public int GetProductCount()
        {
            try
            {
                return driver.FindElements(cartRows).Count;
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
                var products = driver.FindElements(productNames);
                return products.Any(p => p.Text.Contains(productName, StringComparison.OrdinalIgnoreCase));
            }
            catch
            {
                return false;
            }
        }

        public bool AreProductImagesDisplayed()
        {
            try
            {
                var images = driver.FindElements(productImages);
                return images.Count > 0 && images[0].Displayed;
            }
            catch
            {
                return false;
            }
        }

        // Métodos para modificar cantidades
        public void UpdateQuantity(int productIndex, int newQuantity)
        {
            try
            {
                var qtyInputs = driver.FindElements(quantityInputs);
                if (qtyInputs.Count > productIndex)
                {
                    qtyInputs[productIndex].Clear();
                    qtyInputs[productIndex].SendKeys(newQuantity.ToString());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al actualizar cantidad: {ex.Message}");
            }
        }

        public void ClickUpdateButton(int productIndex = 0)
        {
            try
            {
                var updateBtns = driver.FindElements(updateButtons);
                if (updateBtns.Count > productIndex)
                {
                    updateBtns[productIndex].Click();
                    System.Threading.Thread.Sleep(2000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al hacer clic en Update: {ex.Message}");
            }
        }

        public void ClickRemoveButton(int productIndex = 0)
        {
            try
            {
                var removeBtns = driver.FindElements(removeButtons);
                if (removeBtns.Count > productIndex)
                {
                    removeBtns[productIndex].Click();
                    System.Threading.Thread.Sleep(2000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al hacer clic en Remove: {ex.Message}");
            }
        }

        // Métodos para verificar totales
        public string GetSubtotal()
        {
            try
            {
                return driver.FindElement(subtotalRow).Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        public string GetTotal()
        {
            try
            {
                return driver.FindElement(totalRow).Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        public string GetProductTotal(int productIndex = 0)
        {
            try
            {
                var totals = driver.FindElements(totalPrices);
                if (totals.Count > productIndex)
                {
                    return totals[productIndex].Text;
                }
                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        public string GetUnitPrice(int productIndex = 0)
        {
            try
            {
                var prices = driver.FindElements(unitPrices);
                if (prices.Count > productIndex)
                {
                    return prices[productIndex].Text;
                }
                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        public int GetQuantity(int productIndex = 0)
        {
            try
            {
                var qtyInputs = driver.FindElements(quantityInputs);
                if (qtyInputs.Count > productIndex)
                {
                    string qtyText = qtyInputs[productIndex].GetAttribute("value");
                    return int.Parse(qtyText);
                }
                return 0;
            }
            catch
            {
                return 0;
            }
        }

        // Métodos para verificar mensajes
        public bool IsEmptyCartMessageDisplayed()
        {
            try
            {
                var element = wait.Until(drv => drv.FindElement(emptyCartMessage));
                return element.Displayed;
            }
            catch
            {
                return false;
            }
        }

        public string GetEmptyCartMessage()
        {
            try
            {
                return driver.FindElement(emptyCartMessage).Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        public bool IsSuccessMessageDisplayed()
        {
            try
            {
                return driver.FindElement(successMessage).Displayed;
            }
            catch
            {
                return false;
            }
        }

        // Métodos para botones de navegación
        public bool IsContinueShoppingButtonDisplayed()
        {
            try
            {
                return driver.FindElement(continueShoppingButton).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public bool IsCheckoutButtonDisplayed()
        {
            try
            {
                return driver.FindElement(checkoutButton).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public void ClickContinueShopping()
        {
            try
            {
                driver.FindElement(continueShoppingButton).Click();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al hacer clic en Continue Shopping: {ex.Message}");
            }
        }

        public void ClickCheckout()
        {
            try
            {
                driver.FindElement(checkoutButton).Click();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al hacer clic en Checkout: {ex.Message}");
            }
        }

        // Método helper para calcular total esperado
        public decimal CalculateExpectedTotal(decimal unitPrice, int quantity)
        {
            return unitPrice * quantity;
        }

        // Método para extraer valor numérico de precio (elimina $, comas, etc.)
        public decimal ExtractPriceValue(string priceText)
        {
            try
            {
                // Eliminar símbolo $, comas y espacios
                string cleanPrice = priceText.Replace("$", "").Replace(",", "").Trim();
                return decimal.Parse(cleanPrice);
            }
            catch
            {
                return 0;
            }
        }
    }
}