namespace BankIO.Tarifas.Domain.Repositories;

public interface ITarifaRepository
{
    Task AdicionarAsync(Entities.Tarifa tarifa, CancellationToken cancellationToken = default);

    Task<Entities.Tarifa?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
}
