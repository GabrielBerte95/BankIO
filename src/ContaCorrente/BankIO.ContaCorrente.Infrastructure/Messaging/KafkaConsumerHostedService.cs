using KafkaFlow;
using Microsoft.Extensions.Hosting;

namespace BankIO.ContaCorrente.Infrastructure.Messaging;

public sealed class KafkaConsumerHostedService(IServiceProvider serviceProvider) : IHostedService
{
    private IKafkaBus? _bus;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _bus = serviceProvider.CreateKafkaBus();
        await _bus.StartAsync(cancellationToken);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_bus is not null)
            await _bus.StopAsync();
    }
}
