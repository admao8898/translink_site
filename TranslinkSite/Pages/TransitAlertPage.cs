using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TranslinkSite.Locators;
using static TranslinkSite.HelperFunctions.RandomCharGenerator;

namespace TranslinkSite.Pages
{
    public class TransitAlertPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;
        private readonly IJavaScriptExecutor js;

        public TransitAlertPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new(driver, TimeSpan.FromSeconds(10));
            js = (IJavaScriptExecutor)driver;

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException));
        }

        public void GoToTransitAlertPage()
        {
            IWebElement hamburgerMenu = driver.FindElements(
                HomePageLocators.HamburgerMenuButton)
                .FirstOrDefault(element => element.Displayed);

            hamburgerMenu?.Click();

            WaitForClickableElement(
                TransitAlertPageLocators.TransitAlertsLink)
                .Click();
        }

        public void GoToTransitAlertSignUpPage()
        {
            JavaScriptClick(TransitAlertPageLocators.SignUpLink);
        }

        public void EnterFirstName(string firstName, string random)
        {
            if (random != "yes" && random != "no")
            {
                throw new ArgumentException(
                    "Random must be either 'yes' or 'no'.",
                    nameof(random));
            }

            string nameValue = firstName;

            if (firstName == null && random == "yes")
            {
                nameValue = RandomWordGenerator(5, "random");
            }

            if (nameValue == null)
            {
                return;
            }

            WaitForClickableElement(
                TransitAlertPageLocators.NameField)
                .SendKeys(nameValue);
        }

        public void EnterEmail(string email)
        {
            WaitForClickableElement(
                TransitAlertPageLocators.EmailField)
                .SendKeys(email);
        }

        public void SubmitForm()
        {
            JavaScriptClick(TransitAlertPageLocators.SubmitButton);
        }

        // Helper methods

        private IWebElement WaitForClickableElement(By locator)
        {
            return wait.Until(d =>
            {
                IWebElement element = d.FindElement(locator);

                return element.Displayed && element.Enabled
                    ? element
                    : null;
            });
        }

        private void JavaScriptClick(By locator)
        {
            wait.Until(d =>
            {
                IWebElement element = d.FindElement(locator);

                if (!element.Displayed || !element.Enabled)
                {
                    return false;
                }

                js.ExecuteScript(
                    "arguments[0].scrollIntoView({block: 'center'});",
                    element);

                js.ExecuteScript(
                    "arguments[0].click();", element);

                return true;
            });
        }
    }
}