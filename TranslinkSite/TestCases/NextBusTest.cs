using System.Threading;
using NUnit.Framework;
using OpenQA.Selenium;
using TranslinkSite.Pages;
using TranslinkSite.Locators;

namespace TranslinkSite.TestCases
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    public class NextBusTest : UITestFixture
    {
        [TestCase("r6", "Scott Road Station", Category = "Smoke")]
        [TestCase("99", "UBC")]
        [TestCase("351", "Bridgeport")]
        public void NextBusRouteInput(string busRoute, string routeDirection)
        {
            NextBusPage nextBusPage = new(driver);
            NextBusPageLocators locators = new();

            nextBusPage.GoToNextBus();

            // Verify Next Bus page has loaded
            Assert.That(
                driver.FindElement(By.TagName("body")).Text,
                Does.Contain(locators.nextBusPageHeader),
                locators.nextBusPageTitleFailMsg);

            // Search and select bus route
            nextBusPage.EnterBusRoute(busRoute);
            nextBusPage.ClickRouteDirection(routeDirection);

            // Display route in map view
            nextBusPage.ClickMapView("Route");

            Thread.Sleep(5000);

            // Verify selected bus route
            Assert.That(
                driver.Url,
                Does.Contain(busRoute).IgnoreCase,
                $"Incorrect bus route displayed. Expected Route {busRoute}.");

            //nextBusPage.TakeScreenShotMapView();
        }

        [Test]
        [Category("Smoke")]
        public void CurrentLocationScreenshot()
        {
            NextBusPage nextBusPage = new(driver);

            nextBusPage.GoToNextBus();
            nextBusPage.ClickCurrentLocation();

            Thread.Sleep(1000);

            // Display current location in map view
            nextBusPage.ClickMapView("GPS");
            nextBusPage.ScrollPageDirection("down");

            Thread.Sleep(3000);

            //nextBusPage.TakeScreenShotMapView();
        }

        [TestCase("99", Category = "Smoke")]
        [TestCase("19")]
        public void BusSchedulesLookUp(string route)
        {
            NextBusPage nextBusPage = new(driver);

            // Navigate to Bus Schedules
            nextBusPage.ClickSchedules_MapsDropdown();
            nextBusPage.ClickBusOption();

            // Verify Bus Schedules page has loaded
            Assert.That(
                driver.Url,
                Does.Contain("bus-schedules"),
                "Bus Schedules page did not load.");

            // Search for bus route
            nextBusPage.EnterBusRoute(route);
        }
    }
}

