using BankIO.BuildingBlocks.Messaging;
using BankIO.Tarifas.Application.Tarifas.Registrar;
using KafkaFlow;
using MediatR;

namespace BankIO.Tarifas.Infrastructure.Messaging;

public sealed class TransferenciaRealizadaHandler(IMediator mediator) : IMessageHandler<TransferenciaRealizada>
{
    public Task Handle(IMessageContext context, TransferenciaRealizada message)
        => mediator.Send(new RegistrarTarifaCommand(message.IdContaCorrente));
}
