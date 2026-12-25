using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TranslinkSite.Locators;
using TranslinkSite.Pages;

namespace TranslinkSite.TestCases
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    public class TripPlannerTest : UITestFixture
    {
        [Test]
        public void TripPlannerLink()
        {
            TripPlannerPage tripPlannerPage = new(driver);

            tripPlannerPage.GoToTripPlannerLink();

            VerifyTripPlannerPage();
        }

        [Test]
        public void TripPlannerURL()
        {
            TripPlannerPage tripPlannerPage = new(driver);

            tripPlannerPage.GoToTripPlannerURL();

            VerifyTripPlannerPage();
        }

        [TestCase(
            "SFU",
            "UBC",
            "Simon+Fraser+University",
            "University+of+British+Columbia")]
        public void TripPlannerGMapVerify(
            string startPoint,
            string endPoint,
            string expectedStartPoint,
            string expectedEndPoint)
        {
            TripPlannerPage tripPlannerPage = new(driver);

            tripPlannerPage.GoToTripPlannerURL();
            tripPlannerPage.EnterFromDestinationText(startPoint);
            tripPlannerPage.EnterToDestinationText(endPoint);
            tripPlannerPage.ClickPlanMyTripButton();

            // Wait for Google Maps to load
            WebDriverWait wait = new(
                driver, TimeSpan.FromSeconds(10));

            wait.Until(d => d.Url.Contains("google.com/maps"));

            // Verify Google Maps URL and destinations
            Assert.Multiple(() =>
            {
                Assert.That(
                    driver.Url,
                    Does.Contain("google.com/maps"),
                    "Google Maps did not load.");

                Assert.That(
                    driver.Url,
                    Does.Contain(expectedStartPoint),
                    "Incorrect starting point.");

                Assert.That(
                    driver.Url,
                    Does.Contain(expectedEndPoint),
                    "Incorrect ending point.");
            });
        }

        [TestCase(
            "22nd Street Station",
            "VCC-Clark",
            Category = "Smoke")]
        [TestCase(
            "King Edward Station",
            "Surrey Central Station")]
        public void TripPlannerSampleTrip(
            string startPoint,
            string endPoint)
        {
            TripPlannerPage tripPlannerPage = new(driver);

            tripPlannerPage.GoToTripPlannerURL();
            tripPlannerPage.EnterFromDestinationText(startPoint);
            tripPlannerPage.EnterToDestinationText(endPoint);
        }

        [TestCase("FRASER WEST")]
        [TestCase("MILLENNIUM SKYTRAIN EAST")]
        public void TripPlanTranslinkRouteDropdownSelect(
            string routeDestination)
        {
            TripPlannerPage tripPlannerPage = new(driver);

            tripPlannerPage.GoToTripPlanningTranslink();
            tripPlannerPage.ClickRoutesWidgetTab();
            tripPlannerPage.SelectRouteDropdownOption(routeDestination);

            tripPlannerPage.TakeScreenShotMapView();
        }

        [TestCase("99", "BROADWAY B-LINE WEST")]
        [TestCase("351", "WHITE ROCK CTR/​BRIDGEPORT STN SOUTH")]
        [TestCase("19", "KINGSWAY WEST")]
        public void TripPlanTranslinkRouteSearch(
            string routeNumber,
            string routeDestination)
        {
            TripPlannerPage tripPlannerPage = new(driver);

            tripPlannerPage.GoToTripPlanningTranslink();
            tripPlannerPage.ClickRoutesWidgetTab();
            tripPlannerPage.EnterRouteSearch(routeNumber);
            tripPlannerPage.SelectRouteDropdownOption(routeDestination);

            tripPlannerPage.TakeScreenShotMapView();
        }

        private void VerifyTripPlannerPage()
        {
            TripPlanningPageLocators locators = new();

            Assert.Multiple(() =>
            {
                Assert.That(
                    driver.Url,
                    Does.Contain("translink.ca/trip-planner"),
                    "This is not the Trip Planner page.");

                Assert.That(
                    driver.FindElement(By.TagName("body")).Text,
                    Does.Contain(locators.tripPlannerPageDescription),
                    locators.tripPlannerPageDescriptFailMsg);
            });
        }
    }
}