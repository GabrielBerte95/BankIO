namespace BankIO.ContaCorrente.Domain.Repositories;

public interface IContaCorrenteRepository
{
    Task<Entities.ContaCorrente?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Entities.ContaCorrente?> ObterPorNumeroAsync(int numero, CancellationToken cancellationToken = default);

    Task AdicionarAsync(Entities.ContaCorrente conta, CancellationToken cancellationToken = default);

    Task AtualizarAsync(Entities.ContaCorrente conta, CancellationToken cancellationToken = default);
}
