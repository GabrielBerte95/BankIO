using BankIO.BuildingBlocks.Idempotency;
using BankIO.ContaCorrente.Application.Abstractions;
using BankIO.ContaCorrente.Domain.Repositories;
using BankIO.ContaCorrente.Infrastructure.Persistence;
using BankIO.ContaCorrente.Infrastructure.Mapping;
using BankIO.ContaCorrente.Infrastructure.Persistence.Repositories;
using BankIO.ContaCorrente.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BankIO.ContaCorrente.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' não configurada.");

        services.AddDbContext<ContaCorrenteDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<ISqlConnectionFactory>(_ => new SqlConnectionFactory(connectionString));

        services.AddSingleton<ContaCorrenteMapper>();

        services.AddScoped<IContaCorrenteRepository, ContaCorrenteRepository>();
        services.AddScoped<IMovimentoRepository, MovimentoRepository>();
        services.AddScoped<IIdempotencyStore, IdempotencyStore>();
        services.AddScoped<INumeroContaGenerator, NumeroContaGenerator>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

        return services;
    }

    public static IHost MigrateDatabase(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ContaCorrenteDbContext>();
        context.Database.Migrate();
        return host;
    }
}
