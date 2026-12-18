using DevOpsHub.Server.Data;
using DevOpsHub.Server.Models;
using DevOpsHub.Server.Pipelines;
using DevOpsHub.Server.Security;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Gestión de secretos ──────────────────────────────────────────
// Los secretos se cargan desde variables de entorno seguras.
// En desarrollo: archivo .env local (no versionado).
// En producción: Azure Key Vault + variables del servicio de hosting.
builder.AddSecretManagement();

// ── Validación de secretos al arranque ───────────────────────────
// Verifica que todos los secretos requeridos estén configurados
// desde fuentes seguras (nunca hardcoded en el código fuente).
SecretValidator.Validate(isProduction: !builder.Environment.IsDevelopment());

// ── Base de datos ────────────────────────────────────────────────
// La cadena de conexión se lee SIEMPRE desde variable de entorno.
// Fallback a SQLite local solo en desarrollo.
var connectionString = Environment.GetEnvironmentVariable("DEVOPSHUB_DB_CONNECTION")
    ?? (builder.Environment.IsDevelopment()
        ? "Data Source=devopshub.db"
        : throw new InvalidOperationException(
            "DEVOPSHUB_DB_CONNECTION no está configurada. " +
            "Configure esta variable de entorno en el servicio de hosting o en Azure Key Vault."));

builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(connectionString));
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
