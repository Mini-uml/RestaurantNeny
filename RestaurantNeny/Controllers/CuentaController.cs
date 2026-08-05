using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantNeny.Data;

namespace RestaurantNeny.Controllers
{
    public class CuentaController : Controller
    {
        private readonly AppDbContext _context;


        public CuentaController(AppDbContext context)
        {
            _context = context;
        }



        

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }




       

        [HttpPost]
        public async Task<IActionResult> Login(
            string NombreUsuario,
            string Password)
        {


            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(
                    x => x.NombreUsuario == NombreUsuario
                    &&
                    x.Password == Password
                );



            if (usuario != null)
            {

                HttpContext.Session.SetString(
                    "Usuario",
                    usuario.NombreUsuario
                );


                return RedirectToAction(
                    "Index",
                    "Home"
                );

            }



            ViewBag.Error =
                "Usuario o contraseña incorrectos";


            return View();

        }



        public IActionResult Logout()
        {

            HttpContext.Session.Clear();


            return RedirectToAction("Login");

        }

    }
}