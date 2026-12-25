using NUnit.Framework;
using OpenQA.Selenium;
using TranslinkSite.Pages;

namespace TranslinkSite.TestCases
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    public class SchedulesTest : UITestFixture
    {
        [Test]
        [Category("Smoke")]
        public void VerifySchedulePage()
        {
            SchedulesPage schedulesPage = new(driver);

            schedulesPage.GoToSchedulesPage();

            string pageText = driver.FindElement(By.TagName("body")).Text;

            // Verify Schedules and Maps page description
            Assert.That(
                pageText,
                Does.Contain("Find schedules and maps for bus, SeaBus, SkyTrain, and West Coast Express."),
                "The Schedules and Maps page did not load correctly.");
        }
    }
}