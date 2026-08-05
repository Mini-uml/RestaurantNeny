using NUnit.Framework;
using OpenQA.Selenium;
using RestaurantNeny.Tests.Drivers;

namespace RestaurantNeny.Tests.Utilities
{
    public class BaseTest
    {
        protected IWebDriver driver = null!;


        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.CreateDriver();

            driver.Navigate()
                .GoToUrl("https://localhost:7235/");
        }



        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}