# practica-net-core-EF-tareas

🏗️ La Estructura de Solución en Capas
Vamos a crear una Solución que contendrá 3 Proyectos distintos.

Gestor-Tareas.Web (Capa de Presentación)

Qué es: Un proyecto ASP.NET Core Web App (Model-View-Controller).

Responsabilidad: Manejar las peticiones HTTP, mostrar las Vistas (HTML), y comunicarse con el usuario. Aquí vivirán tus Controllers y Views.

Gestor-Tareas.Servicios (Capa de Lógica de Negocio)

Qué es: Un proyecto Class Library (Biblioteca de clases).

Responsabilidad: Contener la lógica de negocio. Actúa como un puente entre el Controlador y la Base de Datos. Por ejemplo, la lógica de "obtener solo proyectos activos" vivirá aquí.

Gestor-Tareas.Data (Capa de Acceso a Datos)

Qué es: Un proyecto Class Library (Biblioteca de clases).

Responsabilidad: Hablar con la base de datos. Aquí es donde Entity Framework (EF) Core generará tu DbContext y tus clases de entidad (Proyecto, Tarea) usando Database First.

📋 Paso a Paso: Configurando el Proyecto (Database First)
Sigue estas instrucciones en Visual Studio:

Paso 1: Crear la Solución y los Proyectos
Abre Visual Studio y selecciona "Crear un proyecto".

Busca y selecciona la plantilla "Solución en blanco" y llámala Gestor-Tareas-Solucion.

En el Explorador de soluciones, haz clic derecho sobre la Solución y selecciona Agregar -> Nuevo Proyecto.

Busca "Aplicación web de ASP.NET Core (Modelo-Vista-Controlador)" y llámalo Gestor-Tareas.Web.

Vuelve a hacer clic derecho en la Solución y selecciona Agregar -> Nuevo Proyecto.

Busca "Biblioteca de clases" y llámalo Gestor-Tareas.Servicios.

Repite el paso 5 y 6 para crear otra Biblioteca de clases llamada Gestor-Tareas.Data.

Tu explorador de soluciones debería verse así:

Paso 2: Establecer las Dependencias del Proyecto
Esto es fundamental para que los proyectos puedan "verse" entre sí en la dirección correcta.

En el proyecto Gestor-Tareas.Web, haz clic derecho en Dependencias -> Agregar referencia de proyecto... y marca Gestor-Tareas.Servicios.

En el proyecto Gestor-Tareas.Servicios, haz clic derecho en Dependencias -> Agregar referencia de proyecto... y marca Gestor-Tareas.Data.

El flujo es: Web → Servicios → Data. La capa Web NUNCA debe conocer a la capa Data directamente.

Paso 3: Crear la Base de Datos
Ve a SQL Server Management Studio y ejecuta el script SQL que te di en el ejercicio anterior para crear la GestionProyectosDB con sus tablas Proyecto y Tarea.

Paso 4: Scaffolding (Database First) con EF Core
Ahora vamos a hacer que EF Core lea tu base de datos y cree las clases en el proyecto Gestor-Tareas.Data.

Abre la Consola del Administrador de Paquetes (Tools -> NuGet Package Manager -> Package Manager Console).

Asegúrate de que en el menú desplegable "Proyecto predeterminado" de la consola, seleccionas Gestor-Tareas.Data.

Instala los paquetes de EF Core en el proyecto .Data ejecutando estos comandos:

PowerShell

Install-Package Microsoft.EntityFrameworkCore.SqlServer -ProjectName Gestor-Tareas.Data
Install-Package Microsoft.EntityFrameworkCore.Tools -ProjectName Gestor-Tareas.Data
Ahora, ejecuta el comando Scaffold-DbContext. Este comando lee tu DB y genera los modelos.

(Reemplaza "Tu_Server_Name" por el nombre de tu servidor SQL, ej: (localdb)\mssqllocaldb o .\SQLEXPRESS).

PowerShell

Scaffold-DbContext "Server=Tu_Server_Name;Database=GestionProyectosDB;Trusted_Connection=True;Encrypt=False" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Project Gestor-Tareas.Data -ContextDir Context -Context GestionProyectosDbContext
-OutputDir Models: Le dice que ponga las clases Proyecto.cs y Tarea.cs en una carpeta llamada Models (dentro de .Data).

-ContextDir Context: Pone tu DbContext en una carpeta Context.

-Project Gestor-Tareas.Data: Asegura que todo se genere en el proyecto correcto.

Paso 5: Configurar la Conexión (Inyección de Dependencias)
El comando anterior habrá generado un DbContext (GestionProyectosDbContext) en tu proyecto .Data, pero tiene la cadena de conexión harcodeada (escrita directamente). Vamos a moverla a donde corresponde y a registrar el servicio.

En Gestor-Tareas.Web, abre el archivo appsettings.json y agrega tu cadena de conexión:

JSON

{
  "Logging": { ... },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=Tu_Server_Name;Database=GestionProyectosDB;Trusted_Connection=True;Encrypt=False"
  }
}
En Gestor-Tareas.Web, abre el archivo Program.cs. Aquí vamos a "inyectar" el DbContext para que toda la aplicación pueda usarlo.

Busca la línea var builder = WebApplication.CreateBuilder(args);.

Justo debajo, agrega estas líneas:

C#

// 1. Obtener la cadena de conexión
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. Registrar el DbContext (Referencia al proyecto .Data)
//    Necesitarás agregar el 'using' a Gestor_Tareas.Data.Context
builder.Services.AddDbContext<GestionProyectosDbContext>(options =>
    options.UseSqlServer(connectionString));

// 3. (Agregaremos los servicios aquí luego)
// builder.Services.AddScoped<ITareaService, TareaService>();

builder.Services.AddControllersWithViews();
En Gestor-Tareas.Data, ve a la clase GestionProyectosDbContext.cs (en la carpeta Context) y borra el método OnConfiguring. Ya no es necesario porque lo estamos configurando en Program.cs.

¡Y listo! Con esto tienes una base de proyecto limpia, profesional y lista para empezar a programar el ejercicio de "Crear Tarea".