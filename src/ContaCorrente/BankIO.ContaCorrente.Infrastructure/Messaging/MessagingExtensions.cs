using KafkaFlow;
using KafkaFlow.Serializer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BankIO.ContaCorrente.Infrastructure.Messaging;

public static class MessagingExtensions
{
    private const string Topico = "tarifacoes-realizadas";
    private const string GrupoConsumidor = "conta-corrente";

    public static IServiceCollection AddKafkaConsumer(this IServiceCollection services, IConfiguration configuration)
    {
        var brokers = configuration["Kafka:BootstrapServers"] ?? "localhost:29092";

        services.AddKafka(kafka => kafka
            .AddCluster(cluster => cluster
                .WithBrokers(new[] { brokers })
                .AddConsumer(consumer => consumer
                    .Topic(Topico)
                    .WithGroupId(GrupoConsumidor)
                    .WithBufferSize(100)
                    .WithWorkersCount(1)
                    .AddMiddlewares(middlewares => middlewares
                        .AddDeserializer<JsonCoreDeserializer>()
                        .AddTypedHandlers(handlers => handlers
                            .AddHandler<TarifacaoRealizadaHandler>())))));

        services.AddHostedService<KafkaConsumerHostedService>();

        return services;
    }
}
