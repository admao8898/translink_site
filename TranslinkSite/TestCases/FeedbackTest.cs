using NUnit.Framework;
using OpenQA.Selenium;
using TranslinkSite.Pages;
using TranslinkSite.Locators;

namespace TranslinkSite.TestCases
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    public class FeedbackTest : UITestFixture
    {
        [Test]
        public void FeedbackLink()
        {
            FeedbackPage feedbackPage = new(driver);

            feedbackPage.ClickContactLink();
            feedbackPage.ClickShareYourThoughtsLink();

            VerifyFeedbackPage();
        }

        [Test]
        [Category("Smoke")]
        public void FeedbackSiteURL()
        {
            FeedbackPage feedbackPage = new(driver);

            feedbackPage.GoToFeedbackSiteURL();

            VerifyFeedbackPage();
        }

        [Test]
        [Category("Smoke")]
        public void FeedbackVerifyDropdownOptions()
        {
            FeedbackPage feedbackPage = new(driver);

            feedbackPage.ClickContactLink();
            feedbackPage.ClickShareYourThoughtsLink();

            Assert.That(
                driver.Url,
                Does.Contain("feedback"),
                "This is not the Feedback page.");

            string[] expectedDropdownOptions =
            {
                "",
                "LostPropertyFeedback",
                "BusFeedback",
                "SkyTrainFeedback",
                "SeaBusFeedback",
                "WestCoastExpressFeedback",
                "HandyDARTFeedback",
                "HandyDARTTaxiFeedback",
                "WebAndTechnicalFeedback",
                "OtherFeedback"
            };

            feedbackPage.VerifyAllDropdownOptions(
                expectedDropdownOptions);
        }

        [TestCase("Bus")]
        [TestCase("SkyTrain")]
        public void FeedbackNoInput(string feedbackType)
        {
            FeedbackPage feedbackPage = new(driver);
            FeedbackPageLocators locators = new();

            feedbackPage.GoToFeedbackSiteURL();
            feedbackPage.SelectTypeofFeedback(feedbackType);

            string pageText =
                driver.FindElement(By.TagName("body")).Text;

            // Verify feedback-specific fields
            switch (feedbackType)
            {
                case "Bus":
                    Assert.That(
                        pageText,
                        Does.Contain(locators.routeNumberLegend),
                        locators.routeNumberLegendFailMsg);
                    break;

                case "SkyTrain":
                    Assert.That(
                        pageText,
                        Does.Contain(locators.skytrainLineLegend),
                        locators.skytrainLineLegendFailMsg);
                    break;
            }

            // Submit an incomplete feedback form
            feedbackPage.ClickSubmitButton(feedbackType);

            VerifyRequiredFieldMessages();
        }

        [TestCase(
            "Bus", "random", "R5",
            null, null, null,
            "-7", "-3", "6041234567")]

        [TestCase(
            "SkyTrain", "name", null,
            "CanLine", "CanLineWaterfront", "Bridgeport",
            "0", "2", "7781234567",
            Category = "Smoke")]

        public void FeedbackTypePartialFilled(
            string feedbackType,
            string name,
            string routeNumber,
            string skytrainLine,
            string skytrainLineDirection,
            string station,
            string day,
            string time,
            string phoneNumber)
        {
            FeedbackPage feedbackPage = new(driver);

            feedbackPage.GoToFeedbackSiteURL();
            feedbackPage.SelectTypeofFeedback(feedbackType);

            // Enter feedback-specific information
            switch (feedbackType)
            {
                case "Bus":
                    feedbackPage.EnterRouteNumber(routeNumber);
                    break;

                case "SkyTrain":
                    feedbackPage.EnterSkytrainLine(skytrainLine);
                    feedbackPage.ClickSkytrainLineDirection(
                        skytrainLineDirection);
                    feedbackPage.SelectSkyTrainStation(
                        skytrainLineDirection, station);
                    break;
            }

            // Enter common feedback information
            feedbackPage.EnterFirstName(name, feedbackType);
            feedbackPage.EnterIncidentDate(day, feedbackType);
            feedbackPage.EnterIncidentTime(time, feedbackType);
            feedbackPage.EnterPhoneNumber(phoneNumber, feedbackType);

            // Verify response choice interactions
            feedbackPage.EnterResponseChoice("no", feedbackType);
            feedbackPage.EnterResponseChoice("yes", feedbackType);

            // Submit an incomplete feedback form
            feedbackPage.ClickSubmitButton(feedbackType);
        }

        [TestCase("CanLine", "CanLineWaterfront", "King Edward")]
        [TestCase("CanLine", "CanLineRichmond", "Lansdowne")]
        [TestCase("ExpoLine", "ExpLineKingGeorge", "Edmonds")]
        [TestCase("ExpoLine", "ExpLineWaterfront", "Stadium-Chinatown")]
        [TestCase("ExpoLine", "ExpLineProWayUni", "Main Street-Science World")]
        public void FeedbackSTLineDirectionTests(
            string skytrainLine,
            string skytrainLineDirection,
            string station)
        {
            FeedbackPage feedbackPage = new(driver);

            feedbackPage.GoToFeedbackSiteURL();
            feedbackPage.SelectTypeofFeedback("SkyTrain");

            feedbackPage.EnterSkytrainLine(skytrainLine);
            feedbackPage.ClickSkytrainLineDirection(
                skytrainLineDirection);
            feedbackPage.SelectSkyTrainStation(
                skytrainLineDirection, station);

            feedbackPage.TakeScreenShotForm();
        }

        private void VerifyFeedbackPage()
        {
            FeedbackPageLocators locators = new();

            string pageText =
                driver.FindElement(By.TagName("body")).Text;

            Assert.Multiple(() =>
            {
                Assert.That(
                    driver.Url,
                    Does.Contain("translink.ca/feedback"),
                    "This is not the Feedback page.");

                Assert.That(
                    pageText,
                    Does.Contain(locators.feedbackDescription),
                    locators.feedbackDescriptFailMsg);

                Assert.That(
                    pageText,
                    Does.Contain(locators.dropDownTitle),
                    locators.dropDownTitleFailMsg);
            });
        }

        private void VerifyRequiredFieldMessages()
        {
            FeedbackPageLocators locators = new();

            string pageText =
                driver.FindElement(By.TagName("body")).Text;

            Assert.Multiple(() =>
            {
                Assert.That(
                    pageText,
                    Does.Contain(locators.detailsRequiredFieldMsg),
                    locators.detailRequiredFieldFailMsg);

                Assert.That(
                    pageText,
                    Does.Contain(locators.nameRequiredFieldMsg),
                    locators.nameRequiredFieldFailMsg);

                Assert.That(
                    pageText,
                    Does.Contain(locators.emailRequiredFieldMsg),
                    locators.emailRequiredFieldFailMsg);
            });
        }
    }
}