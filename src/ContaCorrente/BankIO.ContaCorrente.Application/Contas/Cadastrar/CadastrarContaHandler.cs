using BankIO.BuildingBlocks.Results;
using BankIO.ContaCorrente.Application.Abstractions;
using BankIO.ContaCorrente.Domain.Repositories;
using BankIO.ContaCorrente.Domain.ValueObjects;
using MediatR;
using Conta = BankIO.ContaCorrente.Domain.Entities.ContaCorrente;

namespace BankIO.ContaCorrente.Application.Contas.Cadastrar;

public sealed class CadastrarContaHandler(
    IContaCorrenteRepository contas,
    IPasswordHasher passwordHasher,
    INumeroContaGenerator numeroGenerator)
    : IRequestHandler<CadastrarContaCommand, Result<CadastrarContaResponse>>
{
    public async Task<Result<CadastrarContaResponse>> Handle(CadastrarContaCommand request, CancellationToken cancellationToken)
    {
        var cpf = Cpf.Criar(request.Cpf);
        if (cpf.IsFailure)
            return Result.Failure<CadastrarContaResponse>(cpf.Error);

        var (hash, salt) = passwordHasher.Hash(request.Senha);
        var senha = Senha.FromHash(hash, salt);

        var numero = await numeroGenerator.GerarAsync(cancellationToken);
        var conta = Conta.Criar(numero, request.Nome, senha);

        await contas.AdicionarAsync(conta, cancellationToken);

        return new CadastrarContaResponse(conta.Id, conta.Numero);
    }
}
