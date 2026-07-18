using BankIO.BuildingBlocks.Results;
using BankIO.ContaCorrente.Application.Abstractions;
using BankIO.ContaCorrente.Domain.Repositories;
using MediatR;

namespace BankIO.ContaCorrente.Application.Contas.Login;

public sealed class EfetuarLoginHandler(
    IContaCorrenteRepository contas,
    IPasswordHasher passwordHasher)
    : IRequestHandler<EfetuarLoginCommand, Result<LoginResponse>>
{
    public async Task<Result<LoginResponse>> Handle(EfetuarLoginCommand request, CancellationToken cancellationToken)
    {
        var conta = await contas.ObterPorNumeroAsync(request.NumeroConta, cancellationToken);

        if (conta is null || !passwordHasher.Verify(request.Senha, conta.Senha.Hash, conta.Senha.Salt))
            return Result.Failure<LoginResponse>(Error.UserUnauthorized());

        return new LoginResponse(conta.Id);
    }
}
