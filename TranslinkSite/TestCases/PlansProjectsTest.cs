using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TranslinkSite.Pages;

namespace TranslinkSite.TestCases
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    public class PlansProjectsTest : UITestFixture
    {
        [Test]
        public void PlansProjectPageVerification()
        {
            PlansProjectsPage plansProjectsPage = new(driver);

            plansProjectsPage.ClickPlansProjectsLink();

            VerifyPageContent("Plans and Projects");
        }

        [TestCase("Capstan Station", Category = "Smoke")]
        [TestCase("Bus Projects")]
        [TestCase("Burnaby Mountain Gondola")]
        [Ignore("Project search functionality is currently broken.")]
        public void DesiredProjectLink(string project)
        {
            PlansProjectsPage plansProjectsPage = new(driver);

            plansProjectsPage.ClickPlansProjectsLink();
            VerifyPageContent("Plans and Projects");

            plansProjectsPage.EnterProjectName(project);
            plansProjectsPage.ClickSearchButton();
            plansProjectsPage.ClickDesiredProject(project);

            VerifyPageContent(project);

            plansProjectsPage.TakeScreenShot();
        }

        private void VerifyPageContent(string expectedText)
        {
            WebDriverWait wait = new(
                driver, TimeSpan.FromSeconds(10));

            bool isContentDisplayed = wait.Until(d =>
                d.FindElement(By.TagName("body"))
                    .Text.Contains(expectedText));

            Assert.That(
                isContentDisplayed,
                Is.True,
                $"The page containing '{expectedText}' did not load correctly.");
        }
    }
}