using BankIO.Tarifas.Application.Abstractions;
using KafkaFlow;
using KafkaFlow.Serializer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BankIO.Tarifas.Infrastructure.Messaging;

public static class MessagingExtensions
{
    private const string TopicoConsumido = "transferencias-realizadas";
    private const string GrupoConsumidor = "tarifas";
    private const string TopicoProduzido = "tarifacoes-realizadas";

    public static IServiceCollection AddKafkaMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        var brokers = configuration["Kafka:BootstrapServers"] ?? "localhost:29092";

        services.AddKafka(kafka => kafka
            .AddCluster(cluster => cluster
                .WithBrokers(new[] { brokers })
                .AddConsumer(consumer => consumer
                    .Topic(TopicoConsumido)
                    .WithGroupId(GrupoConsumidor)
                    .WithBufferSize(100)
                    .WithWorkersCount(1)
                    .AddMiddlewares(middlewares => middlewares
                        .AddDeserializer<JsonCoreDeserializer>()
                        .AddTypedHandlers(handlers => handlers
                            .AddHandler<TransferenciaRealizadaHandler>())))
                .AddProducer(TopicoProduzido, producer => producer
                    .DefaultTopic(TopicoProduzido)
                    .AddMiddlewares(middlewares => middlewares
                        .AddSerializer<JsonCoreSerializer>()))));

        services.AddHostedService<KafkaHostedService>();
        services.AddScoped<IMessagePublisher, KafkaTarifaPublisher>();

        return services;
    }
}
