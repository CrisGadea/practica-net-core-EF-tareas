using System;
using System.Collections.Generic;

namespace Gestor_Tareas.Data.Models;

public partial class Tarea
{
    public int IdTarea { get; set; }

    public string Titulo { get; set; } = null!;

    public int IdProyecto { get; set; }

    public virtual Proyecto IdProyectoNavigation { get; set; } = null!;
}
