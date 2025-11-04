using Gestor_Tareas.Data.Models;
using Gestor_Tareas.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // Para el SelectList

namespace Gestor_Tareas.Web.Controllers
{
    public class TareasController : Controller
    {
        // Inyectamos la INTERFAZ del servicio
        private readonly ITareaService _servicio;

        public TareasController(ITareaService servicio)
        {
            _servicio = servicio;
        }

        // --- GET: /Tareas/Crear ---
        // Muestra el formulario
        public IActionResult Crear()
        {
            // Usamos el servicio para cargar el dropdown
            var proyectos = _servicio.ObtenerProyectosActivos();

            // Pasamos la lista a la Vista usando ViewBag
            ViewBag.ProyectosList = new SelectList(proyectos, "IdProyecto", "NombreProyecto");

            return View();
        }

        // --- POST: /Tareas/Crear ---
        // Recibe los datos del formulario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Tarea tarea)
        {
            // Usamos el servicio para guardar la tarea
            _servicio.CrearTarea(tarea);

            // Redirigimos a una página de éxito (o al Index)
            return RedirectToAction("Crear"); // O "Index" si ya lo tuvieras
        }
    }
}