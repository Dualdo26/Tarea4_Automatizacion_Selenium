using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace Tarea4SeleniumAwesomeQA.Pages
{
    public class RegisterPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        // Locators
        private By firstNameInput = By.Id("input-firstname");
        private By lastNameInput = By.Id("input-lastname");
        private By emailInput = By.Id("input-email");
        private By telephoneInput = By.Id("input-telephone");
        private By passwordInput = By.Id("input-password");
        private By confirmPasswordInput = By.Id("input-confirm");
        private By privacyPolicyCheckbox = By.Name("agree");
        private By continueButton = By.XPath("//input[@value='Continue']");
        private By successHeading = By.XPath("//h1[contains(text(), 'Your Account Has Been Created!')]");
        private By errorAlert = By.XPath("//div[contains(@class, 'alert-danger')]");

        public RegisterPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void GoToRegisterPage()
        {
            driver.Navigate().GoToUrl("https://awesomeqa.com/ui/index.php?route=account/register");
        }

        public void FillRegistrationForm(string firstName, string lastName, string email,
            string telephone, string password)
        {
            driver.FindElement(firstNameInput).SendKeys(firstName);
            driver.FindElement(lastNameInput).SendKeys(lastName);
            driver.FindElement(emailInput).SendKeys(email);
            driver.FindElement(telephoneInput).SendKeys(telephone);
            driver.FindElement(passwordInput).SendKeys(password);
            driver.FindElement(confirmPasswordInput).SendKeys(password);
        }

        public void AcceptPrivacyPolicy()
        {
            driver.FindElement(privacyPolicyCheckbox).Click();
        }

        public void ClickContinue()
        {
            driver.FindElement(continueButton).Click();
        }

        public bool IsRegistrationSuccessful()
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

        public bool IsErrorDisplayed()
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

        public string GetErrorMessage()
        {
            try
            {
                return driver.FindElement(errorAlert).Text;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}