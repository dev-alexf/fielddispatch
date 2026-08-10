using FieldDispatch.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FieldDispatch.Infrastructure.Data;

public class FieldDispatchDbContext(DbContextOptions<FieldDispatchDbContext> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Tecnico> Tecnicos => Set<Tecnico>();
    public DbSet<OrdemServico> OrdensServico => Set<OrdemServico>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FieldDispatchDbContext).Assembly);
    }
}
