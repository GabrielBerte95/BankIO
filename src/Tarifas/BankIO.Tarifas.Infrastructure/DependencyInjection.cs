using BankIO.Tarifas.Domain.Repositories;
using BankIO.Tarifas.Infrastructure.Mapping;
using BankIO.Tarifas.Infrastructure.Persistence;
using BankIO.Tarifas.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BankIO.Tarifas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' não configurada.");

        services.AddDbContext<TarifasDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<ISqlConnectionFactory>(_ => new SqlConnectionFactory(connectionString));

        services.AddSingleton<TarifaMapper>();
        services.AddScoped<ITarifaRepository, TarifaRepository>();

        return services;
    }

    public static IHost MigrateDatabase(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TarifasDbContext>();
        context.Database.Migrate();
        return host;
    }
}
