using CurrencyConverter.Application.Interfaces;
using CurrencyConverter.Infrastructure.Caching;
using CurrencyConverter.Infrastructure.Factories;
using CurrencyConverter.Infrastructure.Observability;
using CurrencyConverter.Infrastructure.Options;
using CurrencyConverter.Infrastructure.Providers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Extensions.Http;

namespace CurrencyConverter.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<FrankfurterOptions>(configuration.GetSection(FrankfurterOptions.SectionName));
        services.AddTransient<FrankfurterLoggingHandler>();

        services.AddHttpClient<FrankfurterCurrencyProvider>((serviceProvider, httpClient) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<FrankfurterOptions>>().Value;
            httpClient.BaseAddress = new Uri(options.BaseUrl);
        })
        .AddHttpMessageHandler<FrankfurterLoggingHandler>()
        .AddPolicyHandler((serviceProvider, _) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<FrankfurterOptions>>().Value;
            return BuildRetryPolicy(options.Resilience);
        })
        .AddPolicyHandler((serviceProvider, _) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<FrankfurterOptions>>().Value;
            return BuildCircuitBreakerPolicy(options.Resilience);
        });

        services.AddScoped<ICurrencyProvider>(serviceProvider =>
            serviceProvider.GetRequiredService<FrankfurterCurrencyProvider>());
        services.AddScoped<ICurrencyProviderFactory, CurrencyProviderFactory>();
        services.AddSingleton<ICacheService, MemoryCacheService>();

        return services;
    }

    private static IAsyncPolicy<HttpResponseMessage> BuildRetryPolicy(FrankfurterResilienceOptions options)
    {
        var retryCount = Math.Max(1, options.RetryCount);
        var baseDelaySeconds = Math.Max(1, options.BaseDelaySeconds);

        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(retryCount, attempt => TimeSpan.FromSeconds(Math.Pow(baseDelaySeconds, attempt)));
    }

    private static IAsyncPolicy<HttpResponseMessage> BuildCircuitBreakerPolicy(FrankfurterResilienceOptions options)
    {
        var handledEventsAllowedBeforeBreaking = Math.Max(2, options.HandledEventsAllowedBeforeBreaking);
        var breakDurationSeconds = Math.Max(5, options.BreakDurationSeconds);

        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(handledEventsAllowedBeforeBreaking, TimeSpan.FromSeconds(breakDurationSeconds));
    }
}
