using BankIO.BuildingBlocks.Results;
using MediatR;

namespace BankIO.ContaCorrente.Application.Contas.Inativar;

public sealed record InativarContaCommand(Guid IdConta, string Senha) : IRequest<Result>;
