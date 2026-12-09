namespace DevOpsHub.Server.Pipelines;

public record ResultadoEjecucion(string Estado, string Etapa);

public interface IEjecutorPipeline
{
    ResultadoEjecucion Ejecutar();
}

// Simula el pipeline. Un ejecutor real podrá sustituirlo sin cambiar el servicio.
public class EjecutorSimulado : IEjecutorPipeline
{
    private const int PorcentajeExito = 80;

    public ResultadoEjecucion Ejecutar() =>
        Random.Shared.Next(100) < PorcentajeExito
            ? new(EstadoPipeline.Exitoso, EtapaPipeline.Completado)
            : new(EstadoPipeline.Fallido, EtapaPipeline.Pruebas);
}
