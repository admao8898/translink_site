using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TranslinkSite.HelperFunctions;
using TranslinkSite.Locators;
using static TranslinkSite.HelperFunctions.DateTimeGenerator;
using static TranslinkSite.HelperFunctions.RandomCharGenerator;

namespace TranslinkSite.Pages
{
    public class FeedbackPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;
        private readonly IJavaScriptExecutor js;

        public FeedbackPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new(driver, TimeSpan.FromSeconds(10));
            js = (IJavaScriptExecutor)driver;

            wait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException));
        }

        public void ClickContactLink()
        {
            IWebElement hamburgerMenu = driver.FindElements(
                FeedbackPageLocators.HamburgerMenuButton)
                .FirstOrDefault(element => element.Displayed);

            if (hamburgerMenu != null)
            {
                hamburgerMenu.Click();
                JavaScriptClick(FeedbackPageLocators.ContactUs);
                return;
            }

            ClickElement(FeedbackPageLocators.ContactUs);
        }

        public void GoToFeedbackLink()
        {
            JavaScriptClick(
                FeedbackPageLocators.CustomerFeedbackLink);
        }

        public void GoToFeedbackSiteURL()
        {
            FeedbackPageLocators locators = new();

            driver.Navigate().GoToUrl(locators.feedbackURL);
        }

        public void ClickShareYourThoughtsLink()
        {
            JavaScriptClick(
                FeedbackPageLocators.ShareYourThoughtsLink);
        }

        public void ClickDropdownSelector()
        {
            ClickElement(
                FeedbackPageLocators.FBTypeDropdownSelector);
        }

        public void VerifyAllDropdownOptions(string[] dropdownList)
        {
            DropdownListVerifier verifier = new();

            verifier.VerifiyDropdownValues(
                driver,
                WaitForClickableElement(
                    FeedbackPageLocators.FBTypeDropdownSelector),
                dropdownList);
        }

        public void SelectTypeofFeedback(string type)
        {
            SelectElement dropdown = new(
                WaitForClickableElement(
                    FeedbackPageLocators.FBTypeDropdownSelector));

            dropdown.SelectByText(type);
        }

        public void ClickSubmitButton(string type)
        {
            By locator = GetFeedbackLocator(
                type,
                FeedbackPageLocators.BusFeedbackSubmitButton,
                FeedbackPageLocators.SkyTrainFeedbackSubmitButton);

            JavaScriptClick(locator);
        }

        public void EnterSkytrainLine(string line)
        {
            By locator = line switch
            {
                "CanLine" => FeedbackPageLocators.CanLineButton,
                "ExpoLine" => FeedbackPageLocators.ExpoLineButton,
                "MillLine" => FeedbackPageLocators.MillLineButton,
                "DoNotKnow" => FeedbackPageLocators.DoNotKnowButton,

                _ => throw new ArgumentException(
                    $"Invalid SkyTrain line: {line}",
                    nameof(line))
            };

            ClickElement(locator);
        }

        public void ClickSkytrainLineDirection(
            string skytrainLineDirection)
        {
            By locator = skytrainLineDirection switch
            {
                "CanLineWaterfront" =>
                    FeedbackPageLocators.CanLineWaterfrontRadioButton,

                "CanLineRichmond" =>
                    FeedbackPageLocators.CanLineRichmondRadioButton,

                "CanLineYVR" =>
                    FeedbackPageLocators.CanLineAirportRadioButton,

                "CanLineDoNotKnow" =>
                    FeedbackPageLocators.CanLineDoNotKnowRadioButton,

                "ExpLineKingGeorge" =>
                    FeedbackPageLocators.ExpLineKGRadioButton,

                "ExpLineProWayUni" =>
                    FeedbackPageLocators.ExpLinePWURadioButton,

                "ExpLineWaterfront" =>
                    FeedbackPageLocators.ExpLineWaterfrontRadioButton,

                "ExpLineDoNotKnow" =>
                    FeedbackPageLocators.ExpLineWaterfrontRadioButton,

                _ => throw new ArgumentException(
                    $"Invalid SkyTrain direction: {skytrainLineDirection}",
                    nameof(skytrainLineDirection))
            };

            JavaScriptClick(locator);
        }

        public void SelectSkyTrainStation(
            string skytrainLineDirection,
            string station)
        {
            By locator = skytrainLineDirection switch
            {
                "CanLineWaterfront" =>
                    FeedbackPageLocators.CanLineWaterfrontDropdownSelector,

                "CanLineRichmond" =>
                    FeedbackPageLocators.CanLineRichmondDropdownSelector,

                "CanLineYVR" =>
                    FeedbackPageLocators.CanLineAirportRadioButtonDropdownSelector,

                "ExpLineKingGeorge" =>
                    FeedbackPageLocators.ExpLineKGDropdownSelector,

                "ExpLineProWayUni" =>
                    FeedbackPageLocators.ExpLinePWURadioDropdownSelector,

                "ExpLineWaterfront" =>
                    FeedbackPageLocators.ExpLineWaterfrontDropdownSelector,

                _ => throw new ArgumentException(
                    $"Invalid SkyTrain station direction: {skytrainLineDirection}",
                    nameof(skytrainLineDirection))
            };

            SelectDropdownOptionByJavaScript(locator, station);
        }

        public void EnterRouteNumber(string routeNumber)
        {
            EnterText(
                FeedbackPageLocators.RouteNumberField,
                routeNumber);
        }

        public void EnterFirstName(string nameType, string type)
        {
            By locator = GetFeedbackLocator(
                type,
                FeedbackPageLocators.BusFirstNameField,
                FeedbackPageLocators.STFirstNameField);

            int nameLength = nameType == "random" ? 8 : 2;

            EnterText(
                locator,
                RandomWordGenerator(nameLength, nameType));
        }

        public void EnterIncidentDate(string date, string type)
        {
            By locator = GetFeedbackLocator(
                type,
                FeedbackPageLocators.BusIncidentDateField,
                FeedbackPageLocators.STIncidentDateField);

            EnterText(locator, SystemDate(date));
        }

        public void EnterIncidentTime(string time, string type)
        {
            By locator = GetFeedbackLocator(
                type,
                FeedbackPageLocators.BusIncidentTimeField,
                FeedbackPageLocators.STIncidentTimeField);

            EnterText(locator, SystemTime(time));
        }

        public void EnterPhoneNumber(string phoneNumber, string type)
        {
            By locator = GetFeedbackLocator(
                type,
                FeedbackPageLocators.BusPhoneNumberField,
                FeedbackPageLocators.STPhoneNumberField);

            EnterText(locator, phoneNumber);
        }

        public void EnterResponseChoice(string choice, string type)
        {
            By locator = (type, choice) switch
            {
                ("Bus", "yes") =>
                    FeedbackPageLocators.BusCustRepResponseYesButton,

                ("Bus", "no") =>
                    FeedbackPageLocators.BusCustRepResponseNoButton,

                ("SkyTrain", "yes") =>
                    FeedbackPageLocators.STCustRepResponseYesButton,

                ("SkyTrain", "no") =>
                    FeedbackPageLocators.STCustRepResponseNoButton,

                _ => throw new ArgumentException(
                    $"Invalid feedback type or response: {type}, {choice}")
            };

            JavaScriptClick(locator);
        }

        public void TakeScreenShotForm()
        {
            TakeScreenShot takeScreenShot = new();

            takeScreenShot.GetRegularScreenshot(driver);
        }

        public void HightlightText(string highLightColour)
        {
            TextHighLightJS highlighter = new();

            highlighter.HighlightElement(
                driver,
                WaitForClickableElement(
                    FeedbackPageLocators.CustomerFeedbackTitle),
                highLightColour);
        }

        // Helper methods

        private By GetFeedbackLocator(
            string type,
            By busLocator,
            By skyTrainLocator)
        {
            return type switch
            {
                "Bus" => busLocator,
                "SkyTrain" => skyTrainLocator,

                _ => throw new ArgumentException(
                    $"Invalid feedback type: {type}. " +
                    "Expected Bus or SkyTrain.",
                    nameof(type))
            };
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

        private void ClickElement(By locator)
        {
            wait.Until(d =>
            {
                IWebElement element = d.FindElement(locator);

                if (!element.Displayed || !element.Enabled)
                {
                    return false;
                }

                try
                {
                    element.Click();
                    return true;
                }
                catch (ElementClickInterceptedException)
                {
                    return false;
                }
            });
        }

        private void EnterText(By locator, string value)
        {
            WaitForClickableElement(locator).SendKeys(value);
        }

        private void JavaScriptClick(By locator)
        {
            wait.Until(d =>
            {
                IWebElement element = d.FindElement(locator);

                js.ExecuteScript(
                    "arguments[0].click();", element);

                return true;
            });
        }

        private void SelectDropdownOptionByJavaScript(
            By locator,
            string optionText)
        {
            wait.Until(d =>
            {
                IWebElement dropdown = d.FindElement(locator);

                return (bool)js.ExecuteScript(
                    """
                    const select = arguments[0];
                    const option = Array.from(select.options)
                        .find(option => option.text === arguments[1]);

                    if (!option) {
                        return false;
                    }

                    select.value = option.value;

                    select.dispatchEvent(
                        new Event('input', { bubbles: true }));

                    select.dispatchEvent(
                        new Event('change', { bubbles: true }));

                    return true;
                    """,
                    dropdown,
                    optionText);
            });
        }
    }
}