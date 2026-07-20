using BankIO.BuildingBlocks.Messaging;
using BankIO.BuildingBlocks.Results;
using BankIO.Transferencia.Application.Abstractions;
using BankIO.Transferencia.Domain.Repositories;
using MediatR;
using DomainTransferencia = BankIO.Transferencia.Domain.Entities.Transferencia;

namespace BankIO.Transferencia.Application.Transferencias.Efetuar;

public sealed class EfetuarTransferenciaHandler(
    ITransferenciaRepository transferencias,
    IContaCorrenteClient contaCorrente,
    IMessagePublisher publisher)
    : IRequestHandler<EfetuarTransferenciaCommand, Result>
{
    public async Task<Result> Handle(EfetuarTransferenciaCommand request, CancellationToken cancellationToken)
    {
        var transferencia = DomainTransferencia.Criar(request.IdContaOrigem, request.IdContaDestino, request.Valor);
        if (transferencia.IsFailure)
            return Result.Failure(transferencia.Error);

        var debito = await contaCorrente.DebitarAsync(request.Senha, request.Valor, cancellationToken);
        if (debito.IsFailure)
            return Result.Failure(debito.Error);

        var credito = await contaCorrente.CreditarAsync(request.IdContaDestino, request.Valor, cancellationToken);
        if (credito.IsFailure)
        {
            await contaCorrente.CreditarAsync(request.IdContaOrigem, request.Valor, cancellationToken);
            return Result.Failure(credito.Error);
        }

        await transferencias.AdicionarAsync(transferencia.Value, cancellationToken);

        await publisher.PublishTransferenciaRealizadaAsync(
            new TransferenciaRealizada(transferencia.Value.Id, request.IdContaOrigem),
            cancellationToken);

        return Result.Success();
    }
}
