using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TranslinkSite.HelperFunctions;
using TranslinkSite.Locators;

namespace TranslinkSite.Pages
{
    public class NextBusPage(IWebDriver driver)
    {
        private readonly IWebDriver driver = driver;
        private readonly WebDriverWait wait = new(driver, TimeSpan.FromSeconds(30));

        public void GoToNextBus()
        {
            NextBusPageLocators locators = new();

            driver.Navigate().GoToUrl(locators.nextBusURL);
        }

        public void EnterBusRoute(string busRoute)
        {
            if (driver.Url.Contains("bus-schedules"))
            {
                IWebElement searchBox = wait.Until(d =>
                {
                    IWebElement element = d.FindElement(
                        NextBusPageLocators.FindScheduleSearchBox);

                    return element.Displayed && element.Enabled
                        ? element
                        : null;
                });

                searchBox.SendKeys(busRoute);

                IWebElement searchButton = driver.FindElement(
                    NextBusPageLocators.FindScheduleButton);

                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].click();", searchButton);

                // Click outside to dismiss any pop-up
                driver.FindElement(By.TagName("body")).Click();

                return;
            }

            IWebElement nextBusField = driver.FindElement(
                NextBusPageLocators.NextBusField);

            nextBusField.SendKeys(busRoute + Keys.Enter);

            driver.FindElement(NextBusPageLocators.NextBusField)
                .SendKeys(Keys.Enter);
        }

        public void ScrollPageDirection(string direction)
        {
            PageScroller scroller = new();

            scroller.ScrollPageBy(driver, direction);
        }

        public void ClickCurrentLocation()
        {
            driver.FindElement(
                NextBusPageLocators.UseCurrentLocationButton)
                .Click();
        }

        public void ClickFindBusRoute()
        {
            IWebElement findBusButton = driver.FindElement(
                NextBusPageLocators.FindNB_Button);

            ((IJavaScriptExecutor)driver).ExecuteScript(
                "arguments[0].click();", findBusButton);
        }

        public void TakeScreenShotMapView()
        {
            TakeScreenShot takeScreenShot = new();

            takeScreenShot.GetRegularScreenshot(driver);
        }

        public void ClickMapView(string viewType)
        {
            By mapViewLocator = viewType switch
            {
                "GPS" => NextBusPageLocators.NearbyMapView,
                "Route" => NextBusPageLocators.RouteMapView,

                _ => throw new ArgumentException(
                    $"Invalid map view type: {viewType}",
                    nameof(viewType))
            };

            driver.FindElement(mapViewLocator).Click();
        }

        public void ClickRouteDirection(string routeDirection)
        {
            string finalXpath = string.Format(
                NextBusPageLocators.RouteDirectionOption,
                routeDirection);

            IWebElement routeOption = wait.Until(d =>
            {
                IWebElement element = d.FindElement(
                    By.XPath(finalXpath));

                return element.Displayed && element.Enabled
                    ? element
                    : null;
            });

            routeOption.Click();
        }

        public void ClickSchedules_MapsDropdown()
        {
            // Open hamburger menu when using mobile view
            IWebElement hamburgerMenu = driver.FindElements(
                HomePageLocators.HamburgerMenuButton)
                .FirstOrDefault(element => element.Displayed);

            hamburgerMenu?.Click();

            IWebElement schedulesDropdown = driver.FindElement(
                NextBusPageLocators.Schedules_MapsDropdown);

            ((IJavaScriptExecutor)driver).ExecuteScript(
                "arguments[0].click();", schedulesDropdown);
        }

        public void ClickBusOption()
        {
            driver.FindElement(NextBusPageLocators.BusOption)
                .Click();
        }
    }
}