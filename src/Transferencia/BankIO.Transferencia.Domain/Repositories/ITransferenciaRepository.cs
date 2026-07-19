namespace BankIO.Transferencia.Domain.Repositories;

public interface ITransferenciaRepository
{
    Task AdicionarAsync(Entities.Transferencia transferencia, CancellationToken cancellationToken = default);

    Task<Entities.Transferencia?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
}
