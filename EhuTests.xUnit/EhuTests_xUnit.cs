using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;

// Enable parallel execution by default in xUnit
[assembly: CollectionBehavior(DisableTestParallelization = false)]

namespace EhuTests.xUnit
{
    public class EhuTests_xUnit : IDisposable
    {
        private IWebDriver driver;
        private const string BaseEn = "https://en.ehuniversity.lt/";
        private const string BaseLt = "https://lt.ehuniversity.lt/";

        public EhuTests_xUnit()
        {
            driver = new ChromeDriver();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        public void Dispose()
        {
            try { driver.Quit(); } catch { }
        }

        private void SafeClick(IWebElement el)
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", el);
        }

        public static IEnumerable<object[]> SearchTerms =>
            new List<object[]> {
                new object[]{ "study programs" },
                new object[]{ "humanities" }
            };

        [Fact(DisplayName = "About page opens"), Trait("Category", "Navigation")]
        public void AboutPage_Should_Open()
        {
            driver.Navigate().GoToUrl(BaseEn);
            var about = driver.FindElements(By.LinkText("About")).FirstOrDefault();
            Assert.NotNull(about);
            SafeClick(about!);
            Assert.Contains("/about", driver.Url.ToLower());
        }

        [Fact(DisplayName = "Language changes to LT"), Trait("Category", "Localization")]
        public void Language_Should_Switch_To_LT()
        {
            driver.Navigate().GoToUrl(BaseEn);
            var lt = driver.FindElements(By.CssSelector("a[href*='lt.ehuniversity.lt']")).FirstOrDefault();
            Assert.NotNull(lt);
            SafeClick(lt!);
            Assert.StartsWith(BaseLt, driver.Url);
        }

        [Theory(DisplayName = "Search returns results"), Trait("Category", "Search")]
        [MemberData(nameof(SearchTerms))]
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

            Assert.Contains(term.Split(" ")[0], driver.PageSource, StringComparison.OrdinalIgnoreCase);
        }
    }
}
