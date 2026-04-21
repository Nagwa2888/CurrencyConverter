using CurrencyConverter.Application.Interfaces;
using CurrencyConverter.Application.Services;
using CurrencyConverter.Domain.Models;

namespace CurrencyConverter.Application.Tests;

public sealed class RatesServiceTests
{
    [Fact]
    public async Task GetLatestRatesAsync_ReturnsMappedLatestResponse()
    {
        var provider = new StubCurrencyProvider
        {
            LatestRates = CreateRates("EUR", new DateOnly(2026, 4, 20), new Dictionary<string, decimal> { ["USD"] = 1.13m })
        };
        var service = CreateService(provider);

        var result = await service.GetLatestRatesAsync("eur");

        Assert.Equal("EUR", result.BaseCurrency);
        Assert.Equal(new DateOnly(2026, 4, 20), result.Date);
        Assert.Equal(1.13m, result.Rates["USD"]);
    }

    [Fact]
    public async Task ConvertAsync_WithRestrictedCurrency_ThrowsArgumentException()
    {
        var provider = new StubCurrencyProvider
        {
            LatestRates = CreateRates("USD", new DateOnly(2026, 4, 20), new Dictionary<string, decimal> { ["EUR"] = 0.89m })
        };
        var service = CreateService(provider);

        var action = () => service.ConvertAsync("TRY", "USD", 100m);

        var exception = await Assert.ThrowsAsync<ArgumentException>(action);
        Assert.Contains("not supported", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ConvertAsync_WithInvalidAmount_ThrowsArgumentException()
    {
        var provider = new StubCurrencyProvider
        {
            LatestRates = CreateRates("USD", new DateOnly(2026, 4, 20), new Dictionary<string, decimal> { ["EUR"] = 0.89m })
        };
        var service = CreateService(provider);

        var action = () => service.ConvertAsync("USD", "EUR", 0m);

        var exception = await Assert.ThrowsAsync<ArgumentException>(action);
        Assert.Contains("greater than zero", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ConvertAsync_WithValidInput_ReturnsConvertedAmount()
    {
        var provider = new StubCurrencyProvider
        {
            LatestRates = CreateRates("USD", new DateOnly(2026, 4, 20), new Dictionary<string, decimal> { ["EUR"] = 0.90m })
        };
        var service = CreateService(provider);

        var result = await service.ConvertAsync("usd", "eur", 100m);

        Assert.Equal("USD", result.From);
        Assert.Equal("EUR", result.To);
        Assert.Equal(90m, result.Result);
    }

    [Fact]
    public async Task ConvertAsync_WhenTargetCurrencyMissing_ThrowsInvalidOperationException()
    {
        var provider = new StubCurrencyProvider
        {
            LatestRates = CreateRates("USD", new DateOnly(2026, 4, 20), new Dictionary<string, decimal> { ["CAD"] = 1.35m })
        };
        var service = CreateService(provider);

        var action = () => service.ConvertAsync("USD", "EUR", 10m);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(action);
        Assert.Contains("not found", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetHistoryAsync_WithInvalidPaging_ThrowsArgumentException()
    {
        var provider = new StubCurrencyProvider
        {
            HistoricalRates =
            [
                CreateRates("EUR", new DateOnly(2026, 4, 1), new Dictionary<string, decimal> { ["USD"] = 1.1m })
            ]
        };
        var service = CreateService(provider);

        var action = () => service.GetHistoryAsync("EUR", new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 3), 0, 10);

        var exception = await Assert.ThrowsAsync<ArgumentException>(action);
        Assert.Contains("page", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetHistoryAsync_ReturnsPaginatedResponse()
    {
        var provider = new StubCurrencyProvider
        {
            HistoricalRates =
            [
                CreateRates("EUR", new DateOnly(2026, 4, 1), new Dictionary<string, decimal> { ["USD"] = 1.11m }),
                CreateRates("EUR", new DateOnly(2026, 4, 2), new Dictionary<string, decimal> { ["USD"] = 1.12m }),
                CreateRates("EUR", new DateOnly(2026, 4, 3), new Dictionary<string, decimal> { ["USD"] = 1.13m })
            ]
        };
        var service = CreateService(provider);

        var result = await service.GetHistoryAsync("EUR", new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 3), 2, 2);

        Assert.Equal(3, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.Single(result.Items);
        Assert.Equal(new DateOnly(2026, 4, 3), result.Items[0].Date);
    }

    private static RatesService CreateService(StubCurrencyProvider provider)
    {
        var factory = new StubCurrencyProviderFactory(provider);
        return new RatesService(factory);
    }

    private static ExchangeRates CreateRates(string baseCurrency, DateOnly date, IReadOnlyDictionary<string, decimal> rates)
    {
        return new ExchangeRates
        {
            BaseCurrency = baseCurrency,
            Date = date,
            Rates = rates
        };
    }

    private sealed class StubCurrencyProviderFactory : ICurrencyProviderFactory
    {
        private readonly ICurrencyProvider _provider;

        public StubCurrencyProviderFactory(ICurrencyProvider provider)
        {
            _provider = provider;
        }

        public ICurrencyProvider GetProvider(string providerKey)
        {
            return _provider;
        }
    }

    private sealed class StubCurrencyProvider : ICurrencyProvider
    {
        public string ProviderKey => "frankfurter";

        public ExchangeRates LatestRates { get; set; } = CreateRates("EUR", new DateOnly(2026, 4, 20), new Dictionary<string, decimal>());

        public IReadOnlyList<ExchangeRates> HistoricalRates { get; set; } = [];

        public IReadOnlyDictionary<string, string> SupportedCurrencies { get; set; } =
            new Dictionary<string, string>
            {
                ["EUR"] = "Euro",
                ["USD"] = "United States Dollar"
            };

        public Task<ExchangeRates> GetLatestRatesAsync(string baseCurrency, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(LatestRates);
        }

        public Task<IReadOnlyList<ExchangeRates>> GetHistoricalRatesAsync(string baseCurrency, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(HistoricalRates);
        }

        public Task<IReadOnlyDictionary<string, string>> GetSupportedCurrenciesAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(SupportedCurrencies);
        }
    }
}
