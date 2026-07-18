using BankIO.ContaCorrente.Application.Abstractions;
using Dapper;

namespace BankIO.ContaCorrente.Infrastructure.Persistence;

public sealed class NumeroContaGenerator(ISqlConnectionFactory connectionFactory) : INumeroContaGenerator
{
    public async Task<int> GerarAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT ISNULL(MAX(NUMERO), 0) + 1 FROM CONTACORRENTE";

        using var connection = connectionFactory.CreateConnection();

        return await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));
    }
}
