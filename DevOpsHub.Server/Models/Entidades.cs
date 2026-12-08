namespace DevOpsHub.Server.Models;

public class Proyecto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Repositorio { get; set; } = "";
    public string Rama { get; set; } = "main";
}

public class Ejecucion
{
    public int Id { get; set; }
    public int ProyectoId { get; set; }
    public string Estado { get; set; } = "";
    public string Etapa { get; set; } = "";
    public DateTime Fecha { get; set; }
}

public class Despliegue
{
    public int Id { get; set; }
    public int ProyectoId { get; set; }
    public int EjecucionId { get; set; }
    public string Entorno { get; set; } = "";
    public DateTime Fecha { get; set; }
}
