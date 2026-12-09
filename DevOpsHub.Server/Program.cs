using DevOpsHub.Server.Data;
using DevOpsHub.Server.Models;
using DevOpsHub.Server.Pipelines;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=devopshub.db"));
builder.Services.AddSingleton<IEjecutorPipeline, EjecutorSimulado>();
builder.Services.AddScoped<IPipelineService, PipelineService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    DatosIniciales.Cargar(scope.ServiceProvider.GetRequiredService<AppDbContext>());

app.UseDefaultFiles();
app.UseStaticFiles();

var api = app.MapGroup("/api");

api.MapGet("/proyectos", async (AppDbContext db) => await db.Proyectos.ToListAsync());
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

api.MapPipelines();

app.Run();
