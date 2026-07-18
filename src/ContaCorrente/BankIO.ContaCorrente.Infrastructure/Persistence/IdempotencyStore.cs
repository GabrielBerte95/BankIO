using BankIO.BuildingBlocks.Idempotency;
using BankIO.ContaCorrente.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankIO.ContaCorrente.Infrastructure.Persistence;

public sealed class IdempotencyStore(ContaCorrenteDbContext context) : IIdempotencyStore
{
    public async Task<string?> GetResultAsync(Guid key, CancellationToken cancellationToken = default)
    {
        var registro = await context.Idempotencias
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.ChaveIdempotencia == key, cancellationToken);

        return registro?.Resultado;
    }

    public async Task SaveAsync(Guid key, string request, string result, CancellationToken cancellationToken = default)
    {
        context.Idempotencias.Add(new IdempotenciaEntity
        {
            ChaveIdempotencia = key,
            Requisicao = request,
            Resultado = result
        });

        await context.SaveChangesAsync(cancellationToken);
    }
}
