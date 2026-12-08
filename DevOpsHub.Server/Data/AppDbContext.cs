using DevOpsHub.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace DevOpsHub.Server.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Proyecto> Proyectos => Set<Proyecto>();
    public DbSet<Ejecucion> Ejecuciones => Set<Ejecucion>();
    public DbSet<Despliegue> Despliegues => Set<Despliegue>();
}
