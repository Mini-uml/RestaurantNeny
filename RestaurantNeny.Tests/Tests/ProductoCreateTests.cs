using NUnit.Framework;
using OpenQA.Selenium;
using RestaurantNeny.Tests.Pages;
using RestaurantNeny.Tests.Utilities;

namespace RestaurantNeny.Tests.Tests
{
    public class ProductoCreateTests : BaseTest
    {

        [Test]
        public void CrearProductoExitoso()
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



            productos.IrACrearProducto();



            productos.CompletarProducto(
                "Hamburguesa Especial",
                "Carne, queso y vegetales",
                "Comida",
                "350"
            );



            productos.GuardarProducto();



            Assert.That(
                productos.ProductoVisible(
                    "Hamburguesa Especial"
                ),
                Is.True
            );

        }

    }
}