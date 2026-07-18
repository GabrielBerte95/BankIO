using BankIO.BuildingBlocks.Results;
using MediatR;

namespace BankIO.ContaCorrente.Application.Contas.Cadastrar;

public sealed record CadastrarContaCommand(string Cpf, string Nome, string Senha)
    : IRequest<Result<CadastrarContaResponse>>;
