using BankIO.BuildingBlocks.Results;
using MediatR;

namespace BankIO.ContaCorrente.Application.Contas.Creditar;

public sealed record CreditarContaCommand(Guid IdConta, decimal Valor) : IRequest<Result>;
