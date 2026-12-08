using DevOpsHub.Server.Data;
using DevOpsHub.Server.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=devopshub.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    DatosIniciales.Cargar(scope.ServiceProvider.GetRequiredService<AppDbContext>());

app.UseDefaultFiles();
app.UseStaticFiles();

var api = app.MapGroup("/api");

api.MapGet("/proyectos", async (AppDbContext db) => await db.Proyectos.ToListAsync());
api.MapGet("/ejecuciones", async (AppDbContext db) =>
    await db.Ejecuciones.OrderByDescending(e => e.Id).ToListAsync());
api.MapGet("/despliegues", async (AppDbContext db) =>
    await db.Despliegues.OrderByDescending(d => d.Id).ToListAsync());

api.MapPost("/proyectos", async (Proyecto p, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(p.Nombre) || string.IsNullOrWhiteSpace(p.Repositorio))
        return Results.BadRequest("El nombre y el repositorio son obligatorios.");
    p.Id = 0;
    db.Proyectos.Add(p);
    await db.SaveChangesAsync();
    return Results.Ok(p);
});

// Ejecución SIMULADA del pipeline: todavía no compila ni prueba código real.
api.MapPost("/proyectos/{id:int}/ejecutar", async (int id, AppDbContext db) =>
{
    if (await db.Proyectos.FindAsync(id) is null) return Results.NotFound();
    var exito = Random.Shared.Next(100) < 80;
    var e = new Ejecucion
    {
        ProyectoId = id,
        Estado = exito ? "Exitoso" : "Fallido",
        Etapa = exito ? "Completado" : "Pruebas",
        Fecha = DateTime.Now
    };
    db.Ejecuciones.Add(e);
    await db.SaveChangesAsync();
    return Results.Ok(e);
});

// Solo se despliega una ejecución exitosa (despliegue simulado).
api.MapPost("/ejecuciones/{id:int}/desplegar", async (int id, AppDbContext db) =>
{
    var e = await db.Ejecuciones.FindAsync(id);
    if (e is null) return Results.NotFound();
    if (e.Estado != "Exitoso") return Results.BadRequest("Solo se despliegan ejecuciones exitosas.");
    var d = new Despliegue { ProyectoId = e.ProyectoId, EjecucionId = e.Id, Entorno = "Pruebas", Fecha = DateTime.Now };
    db.Despliegues.Add(d);
    await db.SaveChangesAsync();
    return Results.Ok(d);
});

app.Run();
