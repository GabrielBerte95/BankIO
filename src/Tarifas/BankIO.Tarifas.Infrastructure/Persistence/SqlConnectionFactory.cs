using System.Data;
using Microsoft.Data.SqlClient;

namespace BankIO.Tarifas.Infrastructure.Persistence;

public sealed class SqlConnectionFactory(string connectionString) : ISqlConnectionFactory
{
    public IDbConnection CreateConnection() => new SqlConnection(connectionString);
}
