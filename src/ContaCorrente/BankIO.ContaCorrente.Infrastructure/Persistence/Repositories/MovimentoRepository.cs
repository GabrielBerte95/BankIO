using BankIO.ContaCorrente.Domain.Enums;
using BankIO.ContaCorrente.Domain.Repositories;
using BankIO.ContaCorrente.Infrastructure.Mapping;
using Dapper;
using Movimento = BankIO.ContaCorrente.Domain.Entities.Movimento;

namespace BankIO.ContaCorrente.Infrastructure.Persistence.Repositories;

public sealed class MovimentoRepository(
    ContaCorrenteDbContext context,
    ISqlConnectionFactory connectionFactory,
    ContaCorrenteMapper mapper) : IMovimentoRepository
{
    public async Task AdicionarAsync(Movimento movimento, CancellationToken cancellationToken = default)
    {
        var entity = mapper.ToEntity(movimento);
        context.Movimentos.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Movimento>> ObterPorContaAsync(Guid idContaCorrente, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT IDMOVIMENTO      AS IdMovimento,
                   IDCONTACORRENTE  AS IdContaCorrente,
                   DATAMOVIMENTO    AS DataMovimento,
                   TIPOMOVIMENTO    AS TipoMovimento,
                   VALOR            AS Valor
            FROM MOVIMENTO
            WHERE IDCONTACORRENTE = @IdContaCorrente
            """;

        using var connection = connectionFactory.CreateConnection();

        var linhas = await connection.QueryAsync<MovimentoRow>(
            new CommandDefinition(sql, new { IdContaCorrente = idContaCorrente }, cancellationToken: cancellationToken));

        return linhas
            .Select(linha => Movimento.Reconstituir(
                linha.IdMovimento,
                linha.IdContaCorrente,
                TipoMovimentoExtensions.FromCodigo(linha.TipoMovimento[0]).Value,
                linha.Valor,
                linha.DataMovimento))
            .ToList();
    }

    private sealed record MovimentoRow(
        Guid IdMovimento,
        Guid IdContaCorrente,
        DateTime DataMovimento,
        string TipoMovimento,
        decimal Valor);
}
