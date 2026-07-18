using BankIO.BuildingBlocks.Results;
using BankIO.ContaCorrente.Domain.Enums;
using BankIO.ContaCorrente.Domain.Repositories;
using MediatR;

namespace BankIO.ContaCorrente.Application.Contas.DebitarTarifa;

public sealed class DebitarTarifaHandler(
    IContaCorrenteRepository contas,
    IMovimentoRepository movimentos)
    : IRequestHandler<DebitarTarifaCommand, Result>
{
    public async Task<Result> Handle(DebitarTarifaCommand request, CancellationToken cancellationToken)
    {
        var conta = await contas.ObterPorIdAsync(request.IdConta, cancellationToken);
        if (conta is null)
            return Result.Failure(Error.InvalidAccount());

        var movimento = conta.Movimentar(TipoMovimento.Debito, request.Valor);
        if (movimento.IsFailure)
            return Result.Failure(movimento.Error);

        await movimentos.AdicionarAsync(movimento.Value, cancellationToken);

        return Result.Success();
    }
}
