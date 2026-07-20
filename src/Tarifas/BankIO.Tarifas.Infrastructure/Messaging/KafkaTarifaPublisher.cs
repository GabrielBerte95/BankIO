using BankIO.BuildingBlocks.Messaging;
using BankIO.Tarifas.Application.Abstractions;
using KafkaFlow;
using KafkaFlow.Producers;

namespace BankIO.Tarifas.Infrastructure.Messaging;

public sealed class KafkaTarifaPublisher(IProducerAccessor producerAccessor) : IMessagePublisher
{
    private const string NomeProducer = "tarifacoes-realizadas";

    public async Task PublishTarifacaoRealizadaAsync(TarifacaoRealizada evento, CancellationToken cancellationToken = default)
    {
        var producer = producerAccessor.GetProducer(NomeProducer);
        await producer.ProduceAsync(evento.IdConta.ToString(), evento);
    }
}
