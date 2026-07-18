using BankIO.BuildingBlocks.Results;
using MediatR;

namespace BankIO.ContaCorrente.Application.Contas.Login;

public sealed record EfetuarLoginCommand(int NumeroConta, string Senha)
    : IRequest<Result<LoginResponse>>;
