using NUnit.Framework;
using OpenQA.Selenium;
using RestaurantNeny.Tests.Pages;
using RestaurantNeny.Tests.Utilities;

namespace RestaurantNeny.Tests.Tests
{
    public class ProductoDeleteTests : BaseTest
    {

        [Test]
        public void EliminarProductoExitoso()
        {

            driver.Navigate()
                .GoToUrl("https://localhost:7235/Cuenta/Login");


            driver.FindElement(
                By.Id("UsuarioLogin"))
                .SendKeys("admin");


            driver.FindElement(
                By.Id("PasswordLogin"))
                .SendKeys("123456");


            driver.FindElement(
                By.Id("btnLogin"))
                .Click();



            ProductosPage productos =
                new ProductosPage(driver);



            productos.IrAlMenu();



            productos.EliminarProducto(5);

            productos.ConfirmarEliminar();

            Assert.That(
                driver.Url,
                Does.Contain("Productos")
            );

        }

    }
}
