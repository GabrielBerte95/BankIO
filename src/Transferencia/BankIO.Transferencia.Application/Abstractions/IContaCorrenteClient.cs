using BankIO.BuildingBlocks.Results;

namespace BankIO.Transferencia.Application.Abstractions;

public interface IContaCorrenteClient
{
    Task<Result> DebitarAsync(string senha, decimal valor, CancellationToken cancellationToken = default);

    Task<Result> CreditarAsync(Guid idConta, decimal valor, CancellationToken cancellationToken = default);
}
