using BankIO.Transferencia.Domain.Repositories;
using BankIO.Transferencia.Infrastructure.Mapping;
using Microsoft.EntityFrameworkCore;
using Transferencia = BankIO.Transferencia.Domain.Entities.Transferencia;

namespace BankIO.Transferencia.Infrastructure.Persistence.Repositories;

public sealed class TransferenciaRepository(TransferenciaDbContext context, TransferenciaMapper mapper) : ITransferenciaRepository
{
    public async Task AdicionarAsync(Transferencia transferencia, CancellationToken cancellationToken = default)
    {
        var entity = mapper.ToEntity(transferencia);
        context.Transferencias.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Transferencia?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Transferencias
            .AsNoTracking()
            .FirstOrDefaultAsync(transferencia => transferencia.Id == id, cancellationToken);

        return entity is null ? null : mapper.ToDomain(entity);
    }
}
