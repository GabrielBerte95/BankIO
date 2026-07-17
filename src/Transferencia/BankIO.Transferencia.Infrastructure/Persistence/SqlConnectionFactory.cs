using System.Data;
using Microsoft.Data.SqlClient;

namespace BankIO.Transferencia.Infrastructure.Persistence;

public sealed class SqlConnectionFactory(string connectionString) : ISqlConnectionFactory
{
    public IDbConnection CreateConnection() => new SqlConnection(connectionString);
}
