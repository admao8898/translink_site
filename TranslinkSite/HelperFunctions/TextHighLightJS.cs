using System;
using System.Collections.Generic;
using OpenQA.Selenium;

namespace TranslinkSite.HelperFunctions
{
    public class TextHighLightJS
    {
        private static readonly HashSet<string> allowedColours =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "orange",
                "yellow",
                "green"
            };

        public void HighlightElement(
            IWebDriver driver,
            IWebElement element,
            string highlightColour = "yellow")
        {
            ArgumentNullException.ThrowIfNull(driver);
            ArgumentNullException.ThrowIfNull(element);
            ArgumentException.ThrowIfNullOrWhiteSpace(highlightColour);

            if (!allowedColours.Contains(highlightColour))
            {
                throw new ArgumentException(
                    "Highlight colour must be orange, yellow, or green.",
                    nameof(highlightColour));
            }

            const string highlightJavaScript = """
                const element = arguments[0];

                element.style.outline = '2px solid blue';
                element.style.backgroundColor = arguments[1];
                """;

            ((IJavaScriptExecutor)driver).ExecuteScript(
                highlightJavaScript,
                element,
                highlightColour);
        }
    }
}