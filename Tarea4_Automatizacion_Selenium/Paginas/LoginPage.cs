using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace Tarea4SeleniumAwesomeQA.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        // Locators
        private By emailInput = By.Id("input-email");
        private By passwordInput = By.Id("input-password");
        private By loginButton = By.XPath("//input[@value='Login']");
        private By myAccountHeading = By.XPath("//h2[contains(text(), 'My Account')]");
        private By errorAlert = By.XPath("//div[contains(@class, 'alert-danger')]");
        private By logoutLink = By.LinkText("Logout");

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void GoToLoginPage()
        {
            driver.Navigate().GoToUrl("https://awesomeqa.com/ui/index.php?route=account/login");
        }

        public void Login(string email, string password)
        {
            driver.FindElement(emailInput).SendKeys(email);
            driver.FindElement(passwordInput).SendKeys(password);
            driver.FindElement(loginButton).Click();
        }

        public bool IsLoginSuccessful()
        {
            try
            {
                var element = wait.Until(drv => drv.FindElement(myAccountHeading));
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

        public void Logout()
        {
            try
            {
                driver.FindElement(logoutLink).Click();
            }
            catch
            {
                Console.WriteLine("⚠️ No se encontró el botón de Logout");
            }
        }
    }
}