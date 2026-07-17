using BankIO.ContaCorrente.Domain.Entities;

namespace BankIO.ContaCorrente.Domain.Repositories;

public interface IMovimentoRepository
{
    Task AdicionarAsync(Movimento movimento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Movimento>> ObterPorContaAsync(Guid idContaCorrente, CancellationToken cancellationToken = default);
}
