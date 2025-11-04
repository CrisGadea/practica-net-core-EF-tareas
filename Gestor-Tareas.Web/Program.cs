using Gestor_Tareas.Data.Context;
using Gestor_Tareas.Servicios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Obtener la cadena de conexión
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. Registrar el DbContext (Referencia al proyecto .Data)
//    Necesitarás agregar el 'using' a Gestor_Tareas.Data.Context
builder.Services.AddDbContext<GestionProyectosDbContext>(options =>
    options.UseSqlServer(connectionString));

// 3. (Agregaremos los servicios aquí luego)
// builder.Services.AddScoped<ITareaService, TareaService>();
builder.Services.AddScoped<ITareaService, TareaService>();


// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
