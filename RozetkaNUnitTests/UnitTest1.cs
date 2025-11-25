using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;
using NUnit.Framework;

namespace RozetkaNUnitTests
{
    public class RozetkaPage
    {
        private By _link1;
        private readonly By _h = By.XPath("//h1[contains(@class,'portal__heading')]");
        private IWebDriver driver;
        private WebDriverWait wait;

        public RozetkaPage()
        {
            ChromeOptions options = new ChromeOptions();

            // Приховуємо, що це автотест
            options.AddExcludedArgument("enable-automation");
            options.AddAdditionalOption("useAutomationExtension", false);
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddArgument("--disable-infobars");
            options.AddArgument("--start-maximized");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            driver = new ChromeDriver(options);

            // WebDriverWait для очікування елементів
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Підміна navigator.webdriver
            ((IJavaScriptExecutor)driver).ExecuteScript(
                "Object.defineProperty(navigator, 'webdriver', {get: () => false})");
        }

        public void GoTo()
        {
            Thread.Sleep(3000);
            driver.Navigate().GoToUrl("https://rozetka.com.ua/");
            // Очікуємо, поки документ буде готовий
            new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(drv =>
                ((IJavaScriptExecutor)drv).ExecuteScript("return document.readyState").ToString() == "complete"
            );
            // Коротка пауза, імітація користувача
            Thread.Sleep(2000);

            // Очікуємо, поки головна сторінка завантажиться (наприклад, меню)
            wait.Until(ExpectedConditions.ElementIsVisible(
                By.XPath("//a[@data-testid='fat_menu_category_link']")
            ));
        }

        public void Click(string text)
        {
            Thread.Sleep(1000);

            _link1 = By.XPath($"//a[@data-testid='fat_menu_category_link' and contains(., '{text}')]");
    


            // Очікуємо появу кнопки та її клікабельність
            var link1 = wait.Until(ExpectedConditions.ElementToBeClickable(_link1));

            // Коротка пауза перед кліком (імітація людини)
            Thread.Sleep(1000);

            link1.Click();

            // Пауза після кліку
            Thread.Sleep(1000);

            // Очікуємо, поки заголовок H1 з’явиться
            wait.Until(ExpectedConditions.ElementIsVisible(_h));
        }

        public string GetHText()
        {
            // Очікуємо, поки заголовок H1 буде видимим
            var actual_h1 = wait.Until(ExpectedConditions.ElementIsVisible(_h));

            // Коротка пауза перед поверненням тексту
            Thread.Sleep(2000);

            return actual_h1.Text.Trim();
        }

        public void Close()
        {
            driver.Quit();
        }
    }

    [TestFixture]
    public class Tests
    {
        private RozetkaPage rozetkaPage;

        // [SetUp]
        [OneTimeSetUp]
        public void Setup()
        {
            rozetkaPage = new RozetkaPage();
        }

        [Test]
        public void Test1()
        {
            rozetkaPage.GoTo();
            string category = "Побутова техніка";
            rozetkaPage.Click(category);
            Assert.AreEqual(category, rozetkaPage.GetHText());
        }

        [Test]
        public void Test2()
        {
            rozetkaPage.GoTo();
            string category = "Офіс, школа, книги";
            rozetkaPage.Click(category);
            Assert.AreEqual(category, rozetkaPage.GetHText());
        }

        [Test]
        public void Test3()
        {
            rozetkaPage.GoTo();
            string category = "Спорт і захоплення";
            rozetkaPage.Click(category);
            Assert.AreEqual(category, rozetkaPage.GetHText());
        }

        [Test]
        public void Test4()
        {
            rozetkaPage.GoTo();
            string category = "Енергонезалежність";
            rozetkaPage.Click(category);
            Assert.AreEqual(category, rozetkaPage.GetHText());
        }

        [Test]
        public void Test5()
        {
            rozetkaPage.GoTo();
            string category = "Зоотовари";
            rozetkaPage.Click(category);
            Assert.AreEqual(category, rozetkaPage.GetHText());
        }

        //[TearDown]
        [OneTimeTearDown]
        public void TearDown()
        {
            rozetkaPage.Close();
        }
    }
}
