using NUnit.Framework;
using OpenQA.Selenium;
using RestaurantNeny.Tests.Utilities;

namespace RestaurantNeny.Tests.Tests
{
    public class LoginTests : BaseTest
    {

        [Test]
        public void LoginExitoso()
        {

            var usuario = driver.FindElement(
                By.Id("UsuarioLogin")
            );

            var password = driver.FindElement(
                By.Id("PasswordLogin")
            );


            usuario.SendKeys("admin");

            password.SendKeys("123456");


            driver.FindElement(
                By.Id("btnLogin")
            ).Click();



            Assert.That(
                driver.Url,
                Does.Contain("/Home")
            );

        }
        [Test]
        public void LoginIncorrecto()
        {
            driver.Navigate()
                .GoToUrl("https://localhost:7235/Cuenta/Login");

            driver.FindElement(By.Id("UsuarioLogin"))
                .SendKeys("usuarioIncorrecto");

            driver.FindElement(By.Id("PasswordLogin"))
                .SendKeys("12345678");

            driver.FindElement(By.Id("btnLogin"))
                .Click();

            Assert.That(
            driver.PageSource,
            Does.Contain("Usuario o contraseña incorrectos")
            );
        }

    }
}