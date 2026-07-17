using System.Data;

namespace BankIO.Transferencia.Infrastructure.Persistence;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}
