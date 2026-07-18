using BankIO.BuildingBlocks.Results;
using BankIO.ContaCorrente.Domain.Repositories;
using BankIO.ContaCorrente.Domain.Services;
using MediatR;

namespace BankIO.ContaCorrente.Application.Contas.ConsultarSaldo;

public sealed class ConsultarSaldoHandler(
    IContaCorrenteRepository contas,
    IMovimentoRepository movimentos)
    : IRequestHandler<ConsultarSaldoQuery, Result<SaldoResponse>>
{
    public async Task<Result<SaldoResponse>> Handle(ConsultarSaldoQuery request, CancellationToken cancellationToken)
    {
        var conta = await contas.ObterPorIdAsync(request.IdConta, cancellationToken);
        if (conta is null)
            return Result.Failure<SaldoResponse>(Error.InvalidAccount());

        if (!conta.Ativo)
            return Result.Failure<SaldoResponse>(Error.InactiveAccount());

        var lancamentos = await movimentos.ObterPorContaAsync(conta.Id, cancellationToken);
        var saldo = SaldoCalculator.Calcular(lancamentos);

        return new SaldoResponse(conta.Numero, conta.Nome, DateTime.UtcNow, saldo);
    }
}
