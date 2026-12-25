using System;
using System.Linq;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using TranslinkSite.HelperFunctions;
using TranslinkSite.Locators;

namespace TranslinkSite.Pages
{
    public class TripPlannerPage(IWebDriver driver)
    {
        private readonly IWebDriver driver = driver;
        private readonly WebDriverWait wait = new(driver, TimeSpan.FromSeconds(10));

        public void GoToTripPlannerLink()
        {
            // Open hamburger menu when using mobile view
            if (driver.FindElements(
                TripPlanningPageLocators.HamburgerMenuButton)
                .Any(element => element.Displayed))
            {
                driver.FindElement(
                    TripPlanningPageLocators.HamburgerMenuButton).Click();
            }

            IWebElement tripPlannerLink = driver.FindElement(
                TripPlanningPageLocators.TripPlannerTextLink);

            ((IJavaScriptExecutor)driver).ExecuteScript(
                "arguments[0].click();", tripPlannerLink);
        }

        public void GoToTripPlannerURL()
        {
            TripPlanningPageLocators locators = new();

            driver.Navigate().GoToUrl(locators.tripPlannerURL);
        }

        public void EnterFromDestinationText(string startingPoint)
        {
            driver.FindElement(
                TripPlanningPageLocators.FromTextBox)
                .SendKeys(startingPoint);
        }

        public void EnterToDestinationText(string endPoint)
        {
            driver.FindElement(
                TripPlanningPageLocators.ToTextBox)
                .SendKeys(endPoint);
        }

        public void ClickPlanMyTripButton()
        {
            var existingWindows = driver.WindowHandles.ToList();

            IWebElement planMyTripButton = driver.FindElement(
                TripPlanningPageLocators.PlanMyTripButton);

            ((IJavaScriptExecutor)driver).ExecuteScript(
                "arguments[0].click();", planMyTripButton);

            // Wait for Google Maps to open in a new window
            string newWindow = wait.Until(d =>
                d.WindowHandles.Except(existingWindows).FirstOrDefault());

            driver.SwitchTo().Window(newWindow);

            // Wait for Google Maps navigation
            wait.Until(d => d.Url.Contains("google.com/maps"));
        }

        public void EscKey()
        {
            Actions action = new(driver);

            action.SendKeys(Keys.Escape).Perform();
        }

        public void GoToTripPlanningTranslink()
        {
            TripPlanningPageLocators locators = new();
            GeolocationPermissionGranter permissionGranter = new();

            permissionGranter.GrantGeolocationPermission(
                driver, locators.TLtripPlanningURL);

            driver.Navigate().GoToUrl(locators.TLtripPlanningURL);

            driver.FindElement(
                TripPlanningPageLocators.CloseWelcomeModalButton)
                .Click();
        }

        public void ClickRoutesWidgetTab()
        {
            driver.FindElement(
                TripPlanningPageLocators.RouteWidgetTab)
                .Click();
        }

        public void SelectRouteDropdownOption(string routeOption)
        {
            IWebElement element = wait.Until(d =>
            {
                IWebElement option = d.FindElement(
                    TripPlanningPageLocators.RouteOption(routeOption));

                return option.Displayed && option.Enabled
                    ? option
                    : null;
            });

            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

            js.ExecuteScript(
                "arguments[0].scrollIntoView({block:'center'});",
                element);

            js.ExecuteScript(
                "arguments[0].click();", element);
        }

        public void EnterRouteSearch(string routeOption)
        {
            IWebElement searchInput = driver.FindElement(
                TripPlanningPageLocators.RouteSearchInputField);

            searchInput.Click();
            searchInput.Clear();
            searchInput.SendKeys(routeOption + Keys.Enter);
        }

        public void TakeScreenShotMapView()
        {
            if (TestContext.CurrentContext.Result.Outcome
                != ResultState.Success)
            {
                TakeScreenShot takeScreenShot = new();

                takeScreenShot.GetRegularScreenshot(driver);
            }
        }
    }
}