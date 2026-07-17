using BankIO.ContaCorrente.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankIO.ContaCorrente.Infrastructure.Persistence;

public class ContaCorrenteDbContext(DbContextOptions<ContaCorrenteDbContext> options) : DbContext(options)
{
    public DbSet<ContaCorrenteEntity> ContasCorrentes => Set<ContaCorrenteEntity>();
    public DbSet<MovimentoEntity> Movimentos => Set<MovimentoEntity>();
    public DbSet<IdempotenciaEntity> Idempotencias => Set<IdempotenciaEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContaCorrenteDbContext).Assembly);
    }
}
