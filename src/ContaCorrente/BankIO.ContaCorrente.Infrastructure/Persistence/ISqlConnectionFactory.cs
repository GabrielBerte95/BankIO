using System.Data;

namespace BankIO.ContaCorrente.Infrastructure.Persistence;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}
