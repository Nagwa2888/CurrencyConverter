using CurrencyConverter.Application.Interfaces;
using CurrencyConverter.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyConverter.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IRatesService, RatesService>();
        return services;
    }
}
