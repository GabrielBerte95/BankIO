using BankIO.Transferencia.Application.Abstractions;
using KafkaFlow;
using KafkaFlow.Serializer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BankIO.Transferencia.Infrastructure.Messaging;

public static class MessagingExtensions
{
    private const string TopicoProduzido = "transferencias-realizadas";

    public static IServiceCollection AddKafkaMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        var brokers = configuration["Kafka:BootstrapServers"] ?? "localhost:29092";

        services.AddKafka(kafka => kafka
            .AddCluster(cluster => cluster
                .WithBrokers(new[] { brokers })
                .AddProducer(TopicoProduzido, producer => producer
                    .DefaultTopic(TopicoProduzido)
                    .AddMiddlewares(middlewares => middlewares
                        .AddSerializer<JsonCoreSerializer>()))));

        services.AddHostedService<KafkaHostedService>();
        services.AddScoped<IMessagePublisher, KafkaTransferenciaPublisher>();

        return services;
    }
}
