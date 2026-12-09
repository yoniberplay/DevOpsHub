using DevOpsHub.Server.Data;
using DevOpsHub.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace DevOpsHub.Server.Pipelines;

public interface IPipelineService
{
    Task<List<Ejecucion>> ListarAsync();
    Task<Ejecucion?> EjecutarAsync(int proyectoId);
    Task<ResultadoDespliegue> DesplegarAsync(int ejecucionId);
}

public record ResultadoDespliegue(Despliegue? Despliegue, string? Error, int Codigo);

public class PipelineService(AppDbContext db, IEjecutorPipeline ejecutor) : IPipelineService
{
    private const string EntornoDestino = "Pruebas";

    public Task<List<Ejecucion>> ListarAsync() =>
        db.Ejecuciones.AsNoTracking().OrderByDescending(e => e.Id).ToListAsync();

    public async Task<Ejecucion?> EjecutarAsync(int proyectoId)
    {
        if (await db.Proyectos.FindAsync(proyectoId) is null) return null;

        var resultado = ejecutor.Ejecutar();
        var ejecucion = new Ejecucion
        {
            ProyectoId = proyectoId,
            Estado = resultado.Estado,
            Etapa = resultado.Etapa,
            Fecha = DateTime.Now
        };
        db.Ejecuciones.Add(ejecucion);
        await db.SaveChangesAsync();
        return ejecucion;
    }

    public async Task<ResultadoDespliegue> DesplegarAsync(int ejecucionId)
    {
        var ejecucion = await db.Ejecuciones.FindAsync(ejecucionId);
        if (ejecucion is null)
            return new(null, "La ejecución no existe.", StatusCodes.Status404NotFound);
        if (ejecucion.Estado != EstadoPipeline.Exitoso)
            return new(null, "Solo se despliegan ejecuciones exitosas.", StatusCodes.Status400BadRequest);

        var despliegue = new Despliegue
        {
            ProyectoId = ejecucion.ProyectoId,
            EjecucionId = ejecucion.Id,
            Entorno = EntornoDestino,
            Fecha = DateTime.Now
        };
        db.Despliegues.Add(despliegue);
        await db.SaveChangesAsync();
        return new(despliegue, null, StatusCodes.Status200OK);
    }
}
