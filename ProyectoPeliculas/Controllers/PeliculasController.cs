using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using ProyectoPeliculas.Models;
using System.Diagnostics;

namespace ProyectoPeliculas.Controllers
{
    public class PeliculasController : Controller
    {
        //lista en memoria que almacena las películas   
        private static List<Pelicula> peliculas = new List<Pelicula>();
        private static int contador = 1;//contador para generar IDs

        //metodo principal: muestra el catálogo de películas
        public IActionResult Index()
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Login");
            return View(peliculas);
        }

        //Valida si el usuario inició sesión
        private bool EstaLogueado()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("Usuario"));
        }

        //muestra el formulario para agregar una nueva película
        public IActionResult Agregar()
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Login");
            return View();
        }

        //procesa el registro de una nueva película
        [HttpPost]
        public IActionResult Agregar(Pelicula peli, IFormFile imagen)
        {
            ////validación de modelo
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Revisa los campos: todos son obligatorios";
                return View(peli);
            }

            //validación de imagen
            if (imagen == null || imagen.Length == 0)
            {
                TempData["Error"] = "Debes seleccionar una imagen para la película";
                return View(peli);
            }

            try
            {
                //guarda la imagen en la carpeta wwwroot/imagenes
                var nombreArchivo = Path.GetFileName(imagen.FileName);
                var carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imagenes");
                if (!Directory.Exists(carpeta)) Directory.CreateDirectory(carpeta);

                var ruta = Path.Combine(carpeta, nombreArchivo);
                using (var stream = new FileStream(ruta, FileMode.Create))
                {
                    imagen.CopyTo(stream);
                }

                peli.ImagenRuta = "/imagenes/" + nombreArchivo;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error guardando imagen: {ex.Message}");
                TempData["Error"] = "Hubo un problema al guardar la imagen";
                return View(peli);
            }

            //agrega la película a la lista
            peli.Id = contador++;
            peliculas.Add(peli);
            TempData["Success"] = "Película agregada correctamente";

            return RedirectToAction("Index");
        }

        //muestra el formulario para editar una película existente
        public IActionResult Editar(int id)
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Login");
            var peli = peliculas.FirstOrDefault(p => p.Id == id);
            if (peli == null) return NotFound();
            return View(peli);
        }

        //procesa los cambios al editar una película
        [HttpPost]
        public IActionResult Editar(Pelicula peli, IFormFile? imagen)
        {
            var existente = peliculas.FirstOrDefault(p => p.Id == peli.Id);
            if (existente == null) return NotFound();

            //validación de modelo
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Verifica los datos: todos los campos son obligatorios y el año debe ser válido.";
                return View(peli);
            }

            //actualiza los datos
            existente.Nombre = peli.Nombre;
            existente.Director = peli.Director;
            existente.AnioEstreno = peli.AnioEstreno;
            existente.Sinopsis = peli.Sinopsis;

            //si se sube una nueva imagen, reemplaza la anterior
            if (imagen != null)
            {
                var nombreArchivo = Path.GetFileName(imagen.FileName);
                var carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imagenes");
                if (!Directory.Exists(carpeta)) Directory.CreateDirectory(carpeta);

                var ruta = Path.Combine(carpeta, nombreArchivo);
                using (var stream = new FileStream(ruta, FileMode.Create))
                {
                    imagen.CopyTo(stream);
                }

                existente.ImagenRuta = "/imagenes/" + nombreArchivo;
            }

            TempData["Success"] = "Película actualizada correctamente";
            return RedirectToAction("Index");
        }

        //muestra la vista de confirmación para eliminar una película
        public IActionResult Eliminar(int id)
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Login");

            var peli = peliculas.FirstOrDefault(p => p.Id == id);
            if (peli == null) return NotFound();

            return View(peli);
        }

        //confirma la eliminación de la película seleccionada
        [HttpPost, ActionName("Eliminar")]
        public IActionResult DeleteConfirmed(int id)
        {
            var peli = peliculas.FirstOrDefault(p => p.Id == id);
            if (peli != null)
            {
                peliculas.Remove(peli);
                TempData["Success"] = $"Película eliminada: {peli.Nombre}";
            }
            return RedirectToAction("Index");
        }

        //vista de estadísticas
        public IActionResult Dashboard()
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Login");

            //cálculos a partir de la lista en memoria
            var totalPeliculas = peliculas.Count;
            var promedioAnio = peliculas.Count > 0 ? peliculas.Average(p => p.AnioEstreno) : 0;
            var peliculaMasReciente = peliculas.OrderByDescending(p => p.AnioEstreno).FirstOrDefault();
            var peliculaMasAntigua = peliculas.OrderBy(p => p.AnioEstreno).FirstOrDefault();

            //Envío de datos a la vista mediante ViewBag
            ViewBag.TotalPeliculas = totalPeliculas;
            ViewBag.PromedioAnio = promedioAnio.ToString("0");
            ViewBag.MasReciente = peliculaMasReciente?.Nombre ?? "N/A";
            ViewBag.MasAntigua = peliculaMasAntigua?.Nombre ?? "N/A";

            return View();
        }
    }
}
