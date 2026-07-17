using BankIO.Tarifas.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankIO.Tarifas.Infrastructure.Persistence;

public class TarifasDbContext(DbContextOptions<TarifasDbContext> options) : DbContext(options)
{
    public DbSet<TarifaEntity> Tarifas => Set<TarifaEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TarifasDbContext).Assembly);
    }
}
