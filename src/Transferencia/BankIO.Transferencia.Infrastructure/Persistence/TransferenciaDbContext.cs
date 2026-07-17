using BankIO.Transferencia.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankIO.Transferencia.Infrastructure.Persistence;

public class TransferenciaDbContext(DbContextOptions<TransferenciaDbContext> options) : DbContext(options)
{
    public DbSet<TransferenciaEntity> Transferencias => Set<TransferenciaEntity>();
    public DbSet<IdempotenciaEntity> Idempotencias => Set<IdempotenciaEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TransferenciaDbContext).Assembly);
    }
}
