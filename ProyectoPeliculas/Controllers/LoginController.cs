using Microsoft.AspNetCore.Mvc;

namespace ProyectoPeliculas.Controllers
{
    public class LoginController : Controller
    {

        //muestra el login
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        //procesa el inicio de sesion
        [HttpPost]
        public IActionResult Index(string usuario, string contrasena)
        {
            //credenciales fijas
            if (usuario == "admin" && contrasena == "1234")
            {
                //guarda el usuario en sesion
                HttpContext.Session.SetString("Usuario", usuario);
                //redirige al home de peliculas
                return RedirectToAction("Index", "Peliculas");
            }

            //si las credenciales ingresadas son incorrectas, muestra un error
            ViewBag.Error = "Usuario o contraseña incorrectos.";
            return View();
        }

        //cierre de sesion
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
