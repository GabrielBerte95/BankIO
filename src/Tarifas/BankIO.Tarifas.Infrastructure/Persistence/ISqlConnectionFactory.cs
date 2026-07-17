using System.Data;

namespace BankIO.Tarifas.Infrastructure.Persistence;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}
