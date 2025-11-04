using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using CategoryAttribute = NUnit.Framework.CategoryAttribute;

// Enable parallel execution
[assembly: Parallelizable(ParallelScope.All)]

namespace EhuTests.NUnit
{
    [TestFixture]
    [NonParallelizable] // Class level can be overridden per test
    public class EhuTests_NUnit
    {
        private IWebDriver driver = default!;
        private const string BaseEn = "https://en.ehuniversity.lt/";
        private const string BaseLt = "https://lt.ehuniversity.lt/";

        [SetUp]
        public void SetUp()
        {
            driver = new ChromeDriver();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        [TearDown]
        public void TearDown()
        {
            try { driver.Quit(); } catch { }
        }

        // Data provider
        public static IEnumerable<string> SearchTerms() =>
            new[] { "study programs", "humanities" };

        // Simple helper for click
        private void SafeClick(IWebElement el)
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", el);
        }

        [Test, Category("Navigation")]
        public void AboutPage_Should_Open()
        {
            driver.Navigate().GoToUrl(BaseEn);
            var about = driver.FindElements(By.LinkText("About")).FirstOrDefault();
            Assert.That(about, Is.Not.Null);
            SafeClick(about!);
            Assert.That(driver.Url.ToLower(), Does.Contain("/about"));
        }

        [Test, Category("Localization")]
        public void Language_Should_Switch_To_LT()
        {
            driver.Navigate().GoToUrl(BaseEn);
            var lt = driver.FindElements(By.CssSelector("a[href*='lt.ehuniversity.lt']")).FirstOrDefault();
            Assert.That(lt, Is.Not.Null);
            SafeClick(lt!);
            Assert.That(driver.Url, Does.StartWith(BaseLt));
        }

        [TestCaseSource(nameof(SearchTerms)), Category("Search")]
        public void Search_Should_Return_Results(string term)
        {
            driver.Navigate().GoToUrl(BaseEn);

            var search = driver.FindElements(By.CssSelector("input[type='search']")).FirstOrDefault();
            if (search != null && search.Displayed)
            {
                search.Clear();
                search.SendKeys(term + Keys.Enter);
            }
            else
            {
                driver.Navigate().GoToUrl(BaseEn + $"?s={term.Replace(" ", "+")}");
            }

            Assert.That(driver.PageSource.ToLower(), Does.Contain(term.Split(" ")[0]));
        }
    }
}
