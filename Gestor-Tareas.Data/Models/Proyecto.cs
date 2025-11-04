using System;
using System.Collections.Generic;

namespace Gestor_Tareas.Data.Models;

public partial class Proyecto
{
    public int IdProyecto { get; set; }

    public string NombreProyecto { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
}
