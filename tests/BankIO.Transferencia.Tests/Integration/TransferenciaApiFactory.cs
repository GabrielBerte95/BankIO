using BankIO.BuildingBlocks.AspNetCore.Authentication;
using BankIO.Transferencia.Application.Abstractions;
using BankIO.Transferencia.Infrastructure.Messaging;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MsSql;
using Xunit;

namespace BankIO.Transferencia.Tests.Integration;

public sealed class TransferenciaApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _sqlServer = new MsSqlBuilder().Build();

    public FakeContaCorrenteClient ContaCorrenteClient { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = _sqlServer.GetConnectionString()
            });
        });

        builder.ConfigureServices(services =>
        {
            var kafka = services.SingleOrDefault(descriptor =>
                descriptor.ImplementationType == typeof(KafkaHostedService));

            if (kafka is not null)
                services.Remove(kafka);

            var contaCorrenteClient = services.SingleOrDefault(descriptor =>
                descriptor.ServiceType == typeof(IContaCorrenteClient));

            if (contaCorrenteClient is not null)
                services.Remove(contaCorrenteClient);

            services.AddSingleton<IContaCorrenteClient>(ContaCorrenteClient);
        });
    }

    public string GerarToken(Guid idConta)
    {
        using var scope = Services.CreateScope();
        var tokenGenerator = scope.ServiceProvider.GetRequiredService<IJwtTokenGenerator>();
        return tokenGenerator.GenerateToken(idConta);
    }

    public async Task InitializeAsync() => await _sqlServer.StartAsync();

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _sqlServer.DisposeAsync();
        await base.DisposeAsync();
    }
}
