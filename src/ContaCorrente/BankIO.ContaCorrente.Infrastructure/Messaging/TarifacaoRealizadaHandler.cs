using BankIO.BuildingBlocks.Messaging;
using BankIO.ContaCorrente.Application.Contas.DebitarTarifa;
using KafkaFlow;
using MediatR;

namespace BankIO.ContaCorrente.Infrastructure.Messaging;

public sealed class TarifacaoRealizadaHandler(IMediator mediator) : IMessageHandler<TarifacaoRealizada>
{
    public Task Handle(IMessageContext context, TarifacaoRealizada message)
        => mediator.Send(new DebitarTarifaCommand(message.IdConta, message.Valor));
}
