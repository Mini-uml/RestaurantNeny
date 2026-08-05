using OpenQA.Selenium;
using OpenQA.Selenium.Edge;

namespace RestaurantNeny.Tests.Drivers
{
    public static class DriverFactory
    {
        public static IWebDriver CreateDriver()
        {
            EdgeOptions options = new EdgeOptions();

            options.AddArgument("start-maximized");

            return new EdgeDriver(options);
        }
    }
}