using BankIO.BuildingBlocks.Results;
using BankIO.ContaCorrente.Application.Abstractions;
using BankIO.ContaCorrente.Domain.Repositories;
using MediatR;

namespace BankIO.ContaCorrente.Application.Contas.Inativar;

public sealed class InativarContaHandler(
    IContaCorrenteRepository contas,
    IPasswordHasher passwordHasher)
    : IRequestHandler<InativarContaCommand, Result>
{
    public async Task<Result> Handle(InativarContaCommand request, CancellationToken cancellationToken)
    {
        var conta = await contas.ObterPorIdAsync(request.IdConta, cancellationToken);
        if (conta is null)
            return Result.Failure(Error.InvalidAccount());

        if (!passwordHasher.Verify(request.Senha, conta.Senha.Hash, conta.Senha.Salt))
            return Result.Failure(Error.UserUnauthorized());

        conta.Inativar();
        await contas.AtualizarAsync(conta, cancellationToken);

        return Result.Success();
    }
}
