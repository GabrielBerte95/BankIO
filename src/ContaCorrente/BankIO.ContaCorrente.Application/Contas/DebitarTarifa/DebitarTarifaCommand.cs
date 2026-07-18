using BankIO.BuildingBlocks.Results;
using MediatR;

namespace BankIO.ContaCorrente.Application.Contas.DebitarTarifa;

public sealed record DebitarTarifaCommand(Guid IdConta, decimal Valor) : IRequest<Result>;
