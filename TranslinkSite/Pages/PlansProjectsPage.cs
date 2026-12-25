using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TranslinkSite.HelperFunctions;
using TranslinkSite.Locators;

namespace TranslinkSite.Pages
{
    public class PlansProjectsPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public PlansProjectsPage(IWebDriver driver)
        {
            this.driver = driver;

            wait = new(driver, TimeSpan.FromSeconds(10));

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException),
                typeof(ElementClickInterceptedException));
        }

        public void ClickPlansProjectsLink()
        {
            IWebElement hamburgerMenu = driver.FindElements(
                PlansProjectsPageLocators.HamburgerMenuButton)
                .FirstOrDefault(element => element.Displayed);

            // Mobile navigation
            if (hamburgerMenu != null)
            {
                hamburgerMenu.Click();

                driver.FindElement(
                    PlansProjectsPageLocators.PlansProjectsMobileTab)
                    .Click();

                // Close hamburger menu
                driver.FindElement(
                    PlansProjectsPageLocators.HamburgerMenuButton)
                    .Click();

                return;
            }

            // Desktop navigation
            driver.FindElement(
                PlansProjectsPageLocators.PlansProjectsLink)
                .Click();
        }

        public void EnterProjectName(string projectName)
        {
            IWebElement searchField = WaitForClickableElement(
                PlansProjectsPageLocators.ProjectSearchField);

            searchField.SendKeys(projectName);
        }

        public void ClickSearchButton()
        {
            IWebElement searchButton = WaitForClickableElement(
                PlansProjectsPageLocators.SearchButton);

            ((IJavaScriptExecutor)driver).ExecuteScript(
                "arguments[0].click();", searchButton);
        }

        public void ClickDesiredProject(string projectName)
        {
            By locator = By.LinkText(projectName);

            wait.Until(d =>
            {
                IWebElement element = d.FindElement(locator);

                if (!element.Displayed || !element.Enabled)
                {
                    return false;
                }

                ((IJavaScriptExecutor)d).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});",
                    element);

                element.Click();

                return true;
            });
        }

        public void TakeScreenShot()
        {
            TakeScreenShot takeScreenShot = new();

            takeScreenShot.GetRegularScreenshot(driver);
        }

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
    }
}