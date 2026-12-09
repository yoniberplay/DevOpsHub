namespace DevOpsHub.Server.Pipelines;

public static class PipelineEndpoints
{
    public static void MapPipelines(this IEndpointRouteBuilder api)
    {
        api.MapGet("/ejecuciones", async (IPipelineService pipelines) =>
            await pipelines.ListarAsync());

        api.MapPost("/proyectos/{id:int}/ejecutar", async (int id, IPipelineService pipelines) =>
            await pipelines.EjecutarAsync(id) is { } ejecucion
                ? Results.Ok(ejecucion)
                : Results.NotFound());

        api.MapPost("/ejecuciones/{id:int}/desplegar", async (int id, IPipelineService pipelines) =>
        {
            var resultado = await pipelines.DesplegarAsync(id);
            return resultado.Error is null
                ? Results.Ok(resultado.Despliegue)
                : Results.Problem(resultado.Error, statusCode: resultado.Codigo);
        });
    }
}
