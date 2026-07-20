using BankIO.BuildingBlocks.AspNetCore.Resilience;
using BankIO.BuildingBlocks.Idempotency;
using BankIO.Transferencia.Application.Abstractions;
using BankIO.Transferencia.Domain.Repositories;
using BankIO.Transferencia.Infrastructure.Clients;
using BankIO.Transferencia.Infrastructure.Mapping;
using BankIO.Transferencia.Infrastructure.Persistence;
using BankIO.Transferencia.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BankIO.Transferencia.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' não configurada.");

        services.AddDbContext<TransferenciaDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<ISqlConnectionFactory>(_ => new SqlConnectionFactory(connectionString));

        services.AddSingleton<TransferenciaMapper>();

        services.AddScoped<ITransferenciaRepository, TransferenciaRepository>();
        services.AddScoped<IIdempotencyStore, IdempotencyStore>();

        services.AddHttpContextAccessor();
        services.AddResilientHttpClient<IContaCorrenteClient, ContaCorrenteHttpClient>((_, client) =>
            client.BaseAddress = new Uri(configuration["ContaCorrenteApi:BaseUrl"]
                ?? throw new InvalidOperationException("ContaCorrenteApi:BaseUrl não configurada.")));

        return services;
    }

    public static IHost MigrateDatabase(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TransferenciaDbContext>();
        context.Database.Migrate();
        return host;
    }
}
