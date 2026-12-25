using NUnit.Framework;
using OpenQA.Selenium;
using TranslinkSite.Locators;
using TranslinkSite.Pages;

namespace TranslinkSite.TestCases
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    public class HomeTest : UITestFixture
    {
        [Test]
        [Category("Smoke")]
        public void HomePageContentsVerification()
        {
            HomePage homePage = new(driver);
            HomePageLocators locators = new();

            string pageText = driver.FindElement(By.TagName("body")).Text;

            // Verify homepage content
            Assert.Multiple(() =>
            {
                Assert.That(
                    pageText,
                    Does.Contain(locators.TranslinkTitle),
                    locators.TranslinkTitleErrorMsg);

                Assert.That(
                    pageText,
                    Does.Contain(locators.TranslinkDescript),
                    locators.TranslinkDescriptErrorMsg);
            });

            // Verify hamburger menu navigation
            homePage.ClickFaresHamMenu();
            homePage.GoBackToHomePage();

            // Verify Transit Alerts navigation
            homePage.GoToTransitAlerts();
            homePage.GoBackToHomePage();

            // Verify Contact Us navigation
            homePage.GoToContactUs();
            VerifyPageUrl("contact-information");
            homePage.ClickTranslinkHomePageLogo();

            // Verify Transit Fares navigation
            homePage.GoToFares();
            VerifyPageUrl("transit-fares");
            homePage.ClickTranslinkHomePageLogo();

            // Verify Rider Guide navigation
            homePage.GoToRiderInfo();
            VerifyPageUrl("rider-guide");
            homePage.ClickTranslinkHomePageLogo();

            // Verify Schedules and Maps navigation
            homePage.GoToSchedules();
            VerifyPageUrl("schedules-and-maps");
        }

        private void VerifyPageUrl(string expectedUrl)
        {
            Assert.That(
                driver.Url,
                Does.Contain(expectedUrl),
                $"URL should contain '{expectedUrl}'.");
        }
    }
}