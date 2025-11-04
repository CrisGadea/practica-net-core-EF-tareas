using Gestor_Tareas.Data.Context;
using Gestor_Tareas.Data.Models;

namespace Gestor_Tareas.Servicios
{
    public class TareaService : ITareaService
    {
        // Inyectamos el DbContext
        private readonly GestionProyectosDbContext _context;

        public TareaService(GestionProyectosDbContext context)
        {
            _context = context;
        }

        public void CrearTarea(Tarea nuevaTarea)
        {
            _context.Tareas.Add(nuevaTarea);
            _context.SaveChanges();
        }

        public List<Proyecto> ObtenerProyectosActivos()
        {
            // Lógica de LINQ para obtener solo los activos y ordenarlos
            var proyectos = _context.Proyectos
                                .Where(p => p.Activo == true)
                                .OrderBy(p => p.NombreProyecto)
                                .ToList();
            return proyectos;
        }
    }
}