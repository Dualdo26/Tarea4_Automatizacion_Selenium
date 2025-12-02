using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace Tarea4SeleniumAwesomeQA.Pages
{
    public class CheckoutPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        // Locators - Navegación
        private By checkoutButton = By.XPath("//a[contains(text(), 'Checkout')]");

        // Locators - Login (si no está logueado)
        private By loginEmail = By.Id("input-email");
        private By loginPassword = By.Id("input-password");
        private By loginButton = By.Id("button-login");
        private By continueAsGuestRadio = By.XPath("//input[@value='guest']");
        private By accountContinueButton = By.Id("button-account");

        // Locators - Billing Details (Step 2)
        private By firstNameInput = By.Id("input-payment-firstname");
        private By lastNameInput = By.Id("input-payment-lastname");
        private By addressInput = By.Id("input-payment-address-1");
        private By cityInput = By.Id("input-payment-city");
        private By postCodeInput = By.Id("input-payment-postcode");
        private By countrySelect = By.Id("input-payment-country");
        private By regionSelect = By.Id("input-payment-zone");
        private By billingContinueButton = By.Id("button-payment-address");
        private By existingAddressRadio = By.XPath("//input[@name='payment_address' and @value='existing']");

        // Locators - Delivery Method (Step 3)
        private By flatShippingRadio = By.XPath("//input[@name='shipping_method' and @value='flat.flat']");
        private By deliveryContinueButton = By.Id("button-shipping-method");

        // Locators - Payment Method (Step 4)
        private By cashOnDeliveryRadio = By.XPath("//input[@name='payment_method' and @value='cod']");
        private By termsCheckbox = By.XPath("//input[@name='agree']");
        private By paymentContinueButton = By.Id("button-payment-method");

        // Locators - Confirm Order (Step 5)
        private By orderSummaryTable = By.XPath("//div[@class='table-responsive']//table");
        private By productNamesInSummary = By.XPath("//div[@class='table-responsive']//tbody/tr/td[@class='text-left'][1]");
        private By orderTotalInSummary = By.XPath("//table[@class='table table-bordered table-hover']//tfoot//tr[last()]//td[@class='text-right']");
        private By confirmOrderButton = By.Id("button-confirm");

        // Locators - Confirmación exitosa
        private By successHeading = By.XPath("//h1[contains(text(), 'Your order has been placed')]");
        private By successMessage = By.XPath("//div[@id='content']//p[1]");
        private By continueButton = By.XPath("//a[contains(text(), 'Continue')]");

        // Locators - Errores
        private By errorAlerts = By.XPath("//div[contains(@class, 'alert-danger') or contains(@class, 'text-danger')]");
        private By fieldErrors = By.XPath("//div[contains(@class, 'text-danger')]");

        // Locators - Helper para agregar productos
        private By searchInput = By.Name("search");
        private By searchButton = By.XPath("//button[@class='btn btn-default btn-lg']");
        private By productLinks = By.XPath("//div[@class='product-thumb']//h4/a");
        private By addToCartButtonProduct = By.Id("button-cart");
        private By cartButton = By.Id("cart");
        private By viewCartLink = By.XPath("//a[contains(@href, 'checkout/cart')]");

        public CheckoutPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        public void GoToHomePage()
        {
            driver.Navigate().GoToUrl("https://awesomeqa.com/ui/index.php?route=common/home");
        }

        public void GoToCheckoutPage()
        {
            driver.Navigate().GoToUrl("https://awesomeqa.com/ui/index.php?route=checkout/checkout");
        }

        // ========================================
        // HELPER: Agregar producto y navegar a checkout
        // ========================================

        public void SearchAndAddProduct(string productName, int quantity = 1)
        {
            try
            {
                wait.Until(drv => drv.FindElement(searchInput)).Clear();
                driver.FindElement(searchInput).SendKeys(productName);
                driver.FindElement(searchButton).Click();

                wait.Until(drv => drv.FindElements(productLinks).Count > 0);
                var products = driver.FindElements(productLinks);
                var product = products.FirstOrDefault(p => p.Text.Contains(productName, StringComparison.OrdinalIgnoreCase));
                product?.Click();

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
                Console.WriteLine($" Error al agregar producto: {ex.Message}");
            }
        }

        public void NavigateToCheckoutFromCart()
        {
            try
            {
                driver.FindElement(cartButton).Click();
                System.Threading.Thread.Sleep(1000);
                wait.Until(drv => drv.FindElement(checkoutButton)).Click();
                System.Threading.Thread.Sleep(2000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al navegar a checkout: {ex.Message}");
            }
        }

        // ========================================
        // STEP 1: Login / Account (si no está logueado)
        // ========================================

        public void LoginDuringCheckout(string email, string password)
        {
            try
            {
                wait.Until(drv => drv.FindElement(loginEmail)).SendKeys(email);
                driver.FindElement(loginPassword).SendKeys(password);
                driver.FindElement(loginButton).Click();
                System.Threading.Thread.Sleep(2000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al hacer login: {ex.Message}");
            }
        }

        public void SelectGuestCheckout()
        {
            try
            {
                wait.Until(drv => drv.FindElement(continueAsGuestRadio)).Click();
                driver.FindElement(accountContinueButton).Click();
                System.Threading.Thread.Sleep(2000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al seleccionar guest checkout: {ex.Message}");
            }
        }

        public bool IsLoginRequired()
        {
            try
            {
                // Si detecta el campo de login, necesita autenticación
                return driver.FindElements(loginEmail).Count > 0;
            }
            catch
            {
                return false;
            }
        }

        // ========================================
        // STEP 2: Billing Details
        // ========================================

        public void FillBillingDetails(string firstName, string lastName, string address,
                                       string city, string postCode, string country, string region)
        {
            try
            {
                wait.Until(drv => drv.FindElement(firstNameInput)).Clear();
                driver.FindElement(firstNameInput).SendKeys(firstName);

                driver.FindElement(lastNameInput).Clear();
                driver.FindElement(lastNameInput).SendKeys(lastName);

                driver.FindElement(addressInput).Clear();
                driver.FindElement(addressInput).SendKeys(address);

                driver.FindElement(cityInput).Clear();
                driver.FindElement(cityInput).SendKeys(city);

                driver.FindElement(postCodeInput).Clear();
                driver.FindElement(postCodeInput).SendKeys(postCode);

                // Seleccionar país
                var countryDropdown = new SelectElement(driver.FindElement(countrySelect));
                countryDropdown.SelectByText(country);
                System.Threading.Thread.Sleep(1000); // Esperar que cargue las regiones

                // Seleccionar región
                var regionDropdown = new SelectElement(driver.FindElement(regionSelect));
                regionDropdown.SelectByText(region);

                System.Threading.Thread.Sleep(500);
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al llenar billing details: {ex.Message}");
            }
        }

        public void ClickBillingContinue()
        {
            try
            {
                driver.FindElement(billingContinueButton).Click();
                System.Threading.Thread.Sleep(2000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al hacer clic en billing continue: {ex.Message}");
            }
        }

        public void SelectExistingAddress()
        {
            try
            {
                wait.Until(drv => drv.FindElement(existingAddressRadio)).Click();
                driver.FindElement(billingContinueButton).Click();
                System.Threading.Thread.Sleep(2000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al seleccionar dirección existente: {ex.Message}");
            }
        }

        // ========================================
        // STEP 3: Delivery Method
        // ========================================

        public void SelectFlatShippingRate()
        {
            try
            {
                wait.Until(drv => drv.FindElement(flatShippingRadio)).Click();
                System.Threading.Thread.Sleep(500);
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al seleccionar flat shipping: {ex.Message}");
            }
        }

        public void ClickDeliveryContinue()
        {
            try
            {
                driver.FindElement(deliveryContinueButton).Click();
                System.Threading.Thread.Sleep(2000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al hacer clic en delivery continue: {ex.Message}");
            }
        }

        // ========================================
        // STEP 4: Payment Method
        // ========================================

        public void SelectCashOnDelivery()
        {
            try
            {
                wait.Until(drv => drv.FindElement(cashOnDeliveryRadio)).Click();
                System.Threading.Thread.Sleep(500);
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al seleccionar cash on delivery: {ex.Message}");
            }
        }

        public void AcceptTermsAndConditions()
        {
            try
            {
                driver.FindElement(termsCheckbox).Click();
                System.Threading.Thread.Sleep(500);
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al aceptar términos: {ex.Message}");
            }
        }

        public void ClickPaymentContinue()
        {
            try
            {
                driver.FindElement(paymentContinueButton).Click();
                System.Threading.Thread.Sleep(2000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al hacer clic en payment continue: {ex.Message}");
            }
        }

        // ========================================
        // STEP 5: Confirm Order
        // ========================================

        public bool IsOrderSummaryDisplayed()
        {
            try
            {
                return driver.FindElement(orderSummaryTable).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public bool IsProductInOrderSummary(string productName)
        {
            try
            {
                var products = driver.FindElements(productNamesInSummary);
                return products.Any(p => p.Text.Contains(productName, StringComparison.OrdinalIgnoreCase));
            }
            catch
            {
                return false;
            }
        }

        public string GetOrderTotal()
        {
            try
            {
                return driver.FindElement(orderTotalInSummary).Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        public void ClickConfirmOrder()
        {
            try
            {
                driver.FindElement(confirmOrderButton).Click();
                System.Threading.Thread.Sleep(3000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al confirmar orden: {ex.Message}");
            }
        }

        // ========================================
        // Verificación de confirmación exitosa
        // ========================================

        public bool IsOrderConfirmed()
        {
            try
            {
                var element = wait.Until(drv => drv.FindElement(successHeading));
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
                return driver.FindElement(successMessage).Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        public bool IsContinueButtonDisplayed()
        {
            try
            {
                return driver.FindElement(continueButton).Displayed;
            }
            catch
            {
                return false;
            }
        }

        // ========================================
        // Verificación de errores
        // ========================================

        public bool AreErrorsDisplayed()
        {
            try
            {
                return driver.FindElements(errorAlerts).Count > 0 ||
                       driver.FindElements(fieldErrors).Count > 0;
            }
            catch
            {
                return false;
            }
        }

        public string GetFirstErrorMessage()
        {
            try
            {
                var errors = driver.FindElements(errorAlerts);
                if (errors.Count > 0)
                    return errors[0].Text;

                var fieldErrs = driver.FindElements(fieldErrors);
                if (fieldErrs.Count > 0)
                    return fieldErrs[0].Text;

                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        public bool IsTermsErrorDisplayed()
        {
            try
            {
                var errors = driver.FindElements(errorAlerts);
                return errors.Any(e => e.Text.Contains("Terms", StringComparison.OrdinalIgnoreCase) ||
                                      e.Text.Contains("agree", StringComparison.OrdinalIgnoreCase));
            }
            catch
            {
                return false;
            }
        }

        // ========================================
        // Verificación de redirección
        // ========================================

        public bool IsOnCheckoutPage()
        {
            try
            {
                return driver.Url.Contains("checkout/checkout");
            }
            catch
            {
                return false;
            }
        }

        public bool IsOnLoginPage()
        {
            try
            {
                return driver.Url.Contains("account/login");
            }
            catch
            {
                return false;
            }
        }

        // ========================================
        // Método completo para checkout rápido
        // ========================================

        public void CompleteCheckoutProcess(string email, string password,
                                           string firstName, string lastName,
                                           string address, string city,
                                           string postCode, string country, string region)
        {
            try
            {
                // Login si es necesario
                if (IsLoginRequired())
                {
                    LoginDuringCheckout(email, password);
                }

                System.Threading.Thread.Sleep(2000);

                // Billing Details
                FillBillingDetails(firstName, lastName, address, city, postCode, country, region);
                ClickBillingContinue();

                // Delivery Method
                SelectFlatShippingRate();
                ClickDeliveryContinue();

                // Payment Method
                SelectCashOnDelivery();
                AcceptTermsAndConditions();
                ClickPaymentContinue();

                // Confirm Order
                System.Threading.Thread.Sleep(1000);
                ClickConfirmOrder();
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error en proceso de checkout: {ex.Message}");
            }
        }
    }
}