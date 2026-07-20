using BankIO.Tarifas.Domain.Repositories;
using BankIO.Tarifas.Infrastructure.Mapping;
using Microsoft.EntityFrameworkCore;
using Tarifa = BankIO.Tarifas.Domain.Entities.Tarifa;

namespace BankIO.Tarifas.Infrastructure.Persistence.Repositories;

public sealed class TarifaRepository(TarifasDbContext context, TarifaMapper mapper) : ITarifaRepository
{
    public async Task AdicionarAsync(Tarifa tarifa, CancellationToken cancellationToken = default)
    {
        var entity = mapper.ToEntity(tarifa);
        context.Tarifas.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Tarifa?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Tarifas
            .AsNoTracking()
            .FirstOrDefaultAsync(tarifa => tarifa.Id == id, cancellationToken);

        return entity is null ? null : mapper.ToDomain(entity);
    }
}
