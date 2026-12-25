using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TranslinkSite.Pages;
using TranslinkSite.Locators;

namespace TranslinkSite.TestCases
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    public class TransitAlertsTest : UITestFixture
    {
        [TestCase(null, "yes", Category = "Smoke")]
        public void TAlertSignUpEmptyForm(
            string nameValue,
            string randomize)
        {
            TransitAlertPage transitAlertPage = new(driver);
            TransitAlertPageLocators locators = new();

            transitAlertPage.GoToTransitAlertPage();

            // Verify Transit Alerts page header
            WebDriverWait wait = new(
                driver, TimeSpan.FromSeconds(10));

            IWebElement header = wait.Until(d =>
            {
                IWebElement element = d.FindElement(By.TagName("h1"));

                return element.Displayed &&
                       element.Text.Contains(locators.TransitAlertsPageHeader)
                    ? element
                    : null;
            });

            Assert.That(
                header.Text,
                Does.Contain(locators.TransitAlertsPageHeader),
                locators.signTranAlertHeaderFailMsg);

            transitAlertPage.GoToTransitAlertSignUpPage();
            transitAlertPage.EnterFirstName(nameValue, randomize);
        }

        [TestCase(null, "yes")]
        [TestCase("Jake", "no")]
        [Ignore("Sign-up form validation requires verification.")]
        public void TAlertSignUpNameOnly(
            string nameValue,
            string randomize)
        {
            TransitAlertPage transitAlertPage = new(driver);
            TransitAlertPageLocators locators = new();

            transitAlertPage.GoToTransitAlertPage();
            transitAlertPage.GoToTransitAlertSignUpPage();

            transitAlertPage.EnterFirstName(nameValue, randomize);
            transitAlertPage.SubmitForm();

            string pageText = GetPageText();

            // Verify required field validation
            Assert.Multiple(() =>
            {
                Assert.That(
                    pageText,
                    Does.Not.Contain(locators.expectedNameFailMsg),
                    locators.nameFailMsgMissing);

                Assert.That(
                    pageText,
                    Does.Contain(locators.expectedEmailFailMsg),
                    locators.emailFailMsgMissing);

                Assert.That(
                    pageText,
                    Does.Contain(locators.expectedPasswordFailMsg),
                    locators.passwordFailMsgMissing);

                Assert.That(
                    pageText,
                    Does.Contain(locators.expectedTermsFailMsg),
                    locators.termsFailMsgMissing);
            });
        }

        [TestCase("special_character@$%!.com")]
        [TestCase("special~#$@sample.com")]
        [TestCase("234@#$@email3.com")]
        [Ignore("Email validation requires verification.")]
        public void TAlertInvalidEmailOnly(string emailValue)
        {
            TransitAlertPage transitAlertPage = new(driver);
            TransitAlertPageLocators locators = new();

            transitAlertPage.GoToTransitAlertPage();
            transitAlertPage.GoToTransitAlertSignUpPage();

            transitAlertPage.EnterEmail(emailValue);
            transitAlertPage.SubmitForm();

            Assert.That(
                GetPageText(),
                Does.Contain(locators.expectedEmailFailMsg),
                locators.emailFailMsgMissing);
        }

        [TestCase(
            "sample88_123@example.com",
            "Alex",
            "no",
            Category = "Smoke")]
        [Ignore("Sign-up form validation requires verification.")]
        public void TAlertValidEmailAndName(
            string emailValue,
            string nameValue,
            string randomize)
        {
            TransitAlertPage transitAlertPage = new(driver);
            TransitAlertPageLocators locators = new();

            transitAlertPage.GoToTransitAlertPage();
            transitAlertPage.GoToTransitAlertSignUpPage();

            transitAlertPage.EnterFirstName(nameValue, randomize);
            transitAlertPage.EnterEmail(emailValue);
            transitAlertPage.SubmitForm();

            string pageText = GetPageText();

            // Verify required field validation
            Assert.Multiple(() =>
            {
                Assert.That(
                    pageText,
                    Does.Not.Contain(locators.expectedNameFailMsg),
                    locators.nameFailMsgMissing);

                Assert.That(
                    pageText,
                    Does.Not.Contain(locators.expectedEmailFailMsg),
                    locators.emailFailMsgMissing);

                Assert.That(
                    pageText,
                    Does.Contain(locators.expectedPasswordFailMsg),
                    locators.passwordFailMsgMissing);

                Assert.That(
                    pageText,
                    Does.Contain(locators.expectedTermsFailMsg),
                    locators.termsFailMsgMissing);
            });
        }

        private string GetPageText()
        {
            return driver.FindElement(By.TagName("body")).Text;
        }
    }
}