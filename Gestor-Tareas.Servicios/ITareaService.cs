using System;
using System.Collections.Generic;
using Gestor_Tareas.Data.Models;

namespace Gestor_Tareas.Servicios
{
    public interface ITareaService
    {
        // Método para obtener proyectos para el dropdown
        List<Proyecto> ObtenerProyectosActivos();

        // Método para guardar la nueva tarea
        void CrearTarea(Tarea nuevaTarea);
    }
}
