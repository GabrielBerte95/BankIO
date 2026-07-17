using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BankIO.Transferencia.Infrastructure.Persistence;

public class TransferenciaDbContextFactory : IDesignTimeDbContextFactory<TransferenciaDbContext>
{
    public TransferenciaDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<TransferenciaDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=BankIO.Transferencia;User Id=sa;Password=Your_strong_Passw0rd;TrustServerCertificate=True;Encrypt=False")
            .Options;

        return new TransferenciaDbContext(options);
    }
}
