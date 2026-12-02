using Microsoft.EntityFrameworkCore;

namespace ControleFinancia.Infrastructure.Persistence;

/// <summary>
/// Contexto principal do Entity Framework Core para o SQL Server.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}

