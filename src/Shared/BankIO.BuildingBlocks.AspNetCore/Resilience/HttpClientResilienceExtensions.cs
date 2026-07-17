using Microsoft.Extensions.DependencyInjection;

namespace BankIO.BuildingBlocks.AspNetCore.Resilience;

public static class HttpClientResilienceExtensions
{
    public static IHttpClientBuilder AddResilientHttpClient<TClient, TImplementation>(
        this IServiceCollection services,
        Action<IServiceProvider, HttpClient> configureClient)
        where TClient : class
        where TImplementation : class, TClient
    {
        return (IHttpClientBuilder)services
            .AddHttpClient<TClient, TImplementation>(configureClient)
            .AddStandardResilienceHandler();
    }
}
