using BankIO.BuildingBlocks.Results;
using MediatR;

namespace BankIO.ContaCorrente.Application.Contas.ConsultarSaldo;

public sealed record ConsultarSaldoQuery(Guid IdConta) : IRequest<Result<SaldoResponse>>;
