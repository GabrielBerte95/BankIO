using BankIO.BuildingBlocks.Results;
using BankIO.Transferencia.Application.Abstractions;

namespace BankIO.Transferencia.Tests.Integration;

public sealed class FakeContaCorrenteClient : IContaCorrenteClient
{
    public List<Guid> CreditosChamados { get; } = [];

    public Task<Result> DebitarAsync(string senha, decimal valor, CancellationToken cancellationToken = default)
        => Task.FromResult(Result.Success());

    public Task<Result> CreditarAsync(Guid idConta, decimal valor, CancellationToken cancellationToken = default)
    {
        CreditosChamados.Add(idConta);
        return Task.FromResult(Result.Failure(Error.InvalidAccount()));
    }
}
