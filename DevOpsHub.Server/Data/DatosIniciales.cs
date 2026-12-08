using DevOpsHub.Server.Models;

namespace DevOpsHub.Server.Data;

// Datos de demostración para la vista preliminar.
public static class DatosIniciales
{
    public static void Cargar(AppDbContext db)
    {
        db.Database.EnsureCreated();
        if (db.Proyectos.Any()) return;

        db.Proyectos.Add(new Proyecto { Id = 1, Nombre = "Portal de Clientes", Repositorio = "empresa/portal-clientes" });
        db.Proyectos.Add(new Proyecto { Id = 2, Nombre = "API de Facturación", Repositorio = "empresa/api-facturacion" });
        db.Proyectos.Add(new Proyecto { Id = 3, Nombre = "App de Inventario", Repositorio = "empresa/inventario", Rama = "develop" });

        var ahora = DateTime.Now;
        db.Ejecuciones.Add(new Ejecucion { Id = 1, ProyectoId = 1, Estado = "Exitoso", Etapa = "Completado", Fecha = ahora.AddHours(-5) });
        db.Ejecuciones.Add(new Ejecucion { Id = 2, ProyectoId = 2, Estado = "Fallido", Etapa = "Pruebas", Fecha = ahora.AddHours(-3) });
        db.Ejecuciones.Add(new Ejecucion { Id = 3, ProyectoId = 3, Estado = "Exitoso", Etapa = "Completado", Fecha = ahora.AddHours(-1) });

        db.Despliegues.Add(new Despliegue { Id = 1, ProyectoId = 1, EjecucionId = 1, Entorno = "Pruebas", Fecha = ahora.AddHours(-4) });
        db.SaveChanges();
    }
}
