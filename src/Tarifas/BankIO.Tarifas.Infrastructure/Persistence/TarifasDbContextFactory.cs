using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BankIO.Tarifas.Infrastructure.Persistence;

public class TarifasDbContextFactory : IDesignTimeDbContextFactory<TarifasDbContext>
{
    public TarifasDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<TarifasDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=BankIO.Tarifas;User Id=sa;Password=Your_strong_Passw0rd;TrustServerCertificate=True;Encrypt=False")
            .Options;

        return new TarifasDbContext(options);
    }
}
