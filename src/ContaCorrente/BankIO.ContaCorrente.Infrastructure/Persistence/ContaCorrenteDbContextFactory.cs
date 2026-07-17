using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BankIO.ContaCorrente.Infrastructure.Persistence;

public class ContaCorrenteDbContextFactory : IDesignTimeDbContextFactory<ContaCorrenteDbContext>
{
    public ContaCorrenteDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ContaCorrenteDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=BankIO.ContaCorrente;User Id=sa;Password=Your_strong_Passw0rd;TrustServerCertificate=True;Encrypt=False")
            .Options;

        return new ContaCorrenteDbContext(options);
    }
}
