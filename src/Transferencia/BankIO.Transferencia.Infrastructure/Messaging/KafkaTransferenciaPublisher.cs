using BankIO.BuildingBlocks.Messaging;
using BankIO.Transferencia.Application.Abstractions;
using KafkaFlow.Producers;

namespace BankIO.Transferencia.Infrastructure.Messaging;

public sealed class KafkaTransferenciaPublisher(IProducerAccessor producerAccessor) : IMessagePublisher
{
    private const string NomeProducer = "transferencias-realizadas";

    public async Task PublishTransferenciaRealizadaAsync(TransferenciaRealizada evento, CancellationToken cancellationToken = default)
    {
        var producer = producerAccessor.GetProducer(NomeProducer);
        await producer.ProduceAsync(evento.IdContaCorrente.ToString(), evento);
    }
}
