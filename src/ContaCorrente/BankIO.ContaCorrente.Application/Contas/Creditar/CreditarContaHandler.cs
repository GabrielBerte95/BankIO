using BankIO.BuildingBlocks.Results;
using BankIO.ContaCorrente.Domain.Enums;
using BankIO.ContaCorrente.Domain.Repositories;
using MediatR;

namespace BankIO.ContaCorrente.Application.Contas.Creditar;

public sealed class CreditarContaHandler(
    IContaCorrenteRepository contas,
    IMovimentoRepository movimentos)
    : IRequestHandler<CreditarContaCommand, Result>
{
    public async Task<Result> Handle(CreditarContaCommand request, CancellationToken cancellationToken)
    {
        var conta = await contas.ObterPorIdAsync(request.IdConta, cancellationToken);
        if (conta is null)
            return Result.Failure(Error.InvalidAccount());

        var movimento = conta.Movimentar(TipoMovimento.Credito, request.Valor);
        if (movimento.IsFailure)
            return Result.Failure(movimento.Error);

        await movimentos.AdicionarAsync(movimento.Value, cancellationToken);

        return Result.Success();
    }
}
