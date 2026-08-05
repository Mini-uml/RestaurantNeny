using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace RestaurantNeny.Tests.Pages
{
    public class ProductosPage
    {
        private readonly IWebDriver driver;


        public ProductosPage(IWebDriver driver)
        {
            this.driver = driver;
        }



        public void IrACrearProducto()
        {
            driver.Navigate()
                .GoToUrl("https://localhost:7235/Productos/Create");
        }



        public void IrAlMenu()
        {
            driver.Navigate()
            .GoToUrl("https://localhost:7235/Productos/Index");
        }



        public void CompletarProducto(
            string nombre,
            string descripcion,
            string categoria,
            string precio)
        {

            driver.FindElement(
                By.Id("NombreProducto"))
                .SendKeys(nombre);


            driver.FindElement(
                By.Id("DescripcionProducto"))
                .SendKeys(descripcion);


            driver.FindElement(
                By.Id("CategoriaProducto"))
                .SendKeys(categoria);


            driver.FindElement(
                By.Id("PrecioProducto"))
                .SendKeys(precio);

        }



        public void GuardarProducto()
        {

            driver.FindElement(
                By.Id("btnGuardarProducto"))
                .Click();

        }



        public bool ProductoVisible(string texto)
        {

            WebDriverWait wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(10)
            );


            return wait.Until(d =>
                d.PageSource.Contains(texto)
            );

        }



        public void EditarProducto(int id)
        {
            WebDriverWait wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(10)
            );


            var botonEditar = wait.Until(d =>
                d.FindElement(
                    By.Id($"editar-{id}")
                )
            );


            botonEditar.Click();
        }



        public void CambiarNombre(string nombre)
        {

            var campo = driver.FindElement(
                By.Id("NombreProducto")
            );


            campo.Clear();


            campo.SendKeys(nombre);

        }



        public void ActualizarProducto()
        {

            driver.FindElement(
                By.Id("btnActualizarProducto")
            ).Click();

        }


        public void EliminarProducto(int id)
        {
            WebDriverWait wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(10)
            );


            var botonEliminar = wait.Until(d =>
                d.FindElement(
                    By.Id($"eliminar-{id}")
                )
            );


            botonEliminar.Click();

        }



        public void ConfirmarEliminar()
        {
            WebDriverWait wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(10)
            );


            var boton = wait.Until(d =>
                d.FindElement(
                    By.Id("btnEliminarProducto")
                )
            );


            boton.Click();

        }

        public bool ProductoExiste(string texto)
        {

            return driver.PageSource.Contains(texto);

        }

        public bool ProductoNoExiste(string texto)
        {
            driver.Navigate()
                .GoToUrl("https://localhost:7235/Productos/Index");

            WebDriverWait wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(10)
            );

            wait.Until(d =>
                d.FindElement(By.TagName("table"))
            );

            var tabla = driver.FindElement(
                By.TagName("table")
            );

            return !tabla.Text.Contains(texto);
        }
    }
}