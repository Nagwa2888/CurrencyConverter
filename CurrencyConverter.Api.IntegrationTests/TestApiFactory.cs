using System.Net;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CurrencyConverter.Api.IntegrationTests;

public sealed class TestApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<MockFrankfurterHttpMessageHandler>();
            services.AddSingleton<MockFrankfurterHttpMessageHandler>();

            services.AddHttpClient<CurrencyConverter.Infrastructure.Providers.FrankfurterCurrencyProvider>()
                .ConfigureHttpClient(client =>
                {
                    client.BaseAddress = new Uri("https://api.frankfurter.app/");
                })
                .ConfigurePrimaryHttpMessageHandler(serviceProvider =>
                    serviceProvider.GetRequiredService<MockFrankfurterHttpMessageHandler>());
        });
    }

    public int GetFrankfurterCallCount()
    {
        using var scope = Services.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<MockFrankfurterHttpMessageHandler>();
        return handler.CallCount;
    }
}

public sealed class MockFrankfurterHttpMessageHandler : HttpMessageHandler
{
    private int _callCount;

    public int CallCount => _callCount;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _callCount);

        var url = request.RequestUri?.ToString() ?? string.Empty;

        if (url.Contains("currencies", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(CreateJsonResponse("""
            {
              "AUD": "Australian Dollar",
              "EUR": "Euro",
              "MXN": "Mexican Peso",
              "THB": "Thai Baht",
              "USD": "US Dollar"
            }
            """));
        }

        if (url.Contains("latest", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(CreateJsonResponse("""
            {
              "amount": 1.0,
              "base": "EUR",
              "date": "2026-04-20",
              "rates": {
                "USD": 1.20,
                "EGP": 60.00
              }
            }
            """));
        }

        if (url.Contains("..", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(CreateJsonResponse("""
            {
              "amount": 1.0,
              "base": "EUR",
              "rates": {
                "2026-04-01": { "USD": 1.10 },
                "2026-04-02": { "USD": 1.20 },
                "2026-04-03": { "USD": 1.30 }
              }
            }
            """));
        }

        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        });
    }

    private static HttpResponseMessage CreateJsonResponse(string json)
    {
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
    }
}
