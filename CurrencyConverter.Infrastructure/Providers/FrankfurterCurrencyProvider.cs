using System.Text.Json;
using CurrencyConverter.Application.Interfaces;
using CurrencyConverter.Domain.Models;
using CurrencyConverter.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace CurrencyConverter.Infrastructure.Providers;

public sealed class FrankfurterCurrencyProvider : ICurrencyProvider
{
    private const string SupportedCurrenciesCacheKey = "provider:frankfurter:currencies";

    private readonly HttpClient _httpClient;
    private readonly ICacheService _cacheService;
    private readonly FrankfurterOptions _options;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public FrankfurterCurrencyProvider(
        HttpClient httpClient,
        ICacheService cacheService,
        IOptions<FrankfurterOptions> options)
    {
        _httpClient = httpClient;
        _cacheService = cacheService;
        _options = options.Value;
    }

    public string ProviderKey => _options.ProviderKey;

    public async Task<IReadOnlyDictionary<string, string>> GetSupportedCurrenciesAsync(CancellationToken cancellationToken = default)
    {
        var cacheTtl = TimeSpan.FromMinutes(Math.Max(1, _options.Cache.LatestRatesTtlMinutes));

        return await _cacheService.GetOrCreateAsync(
            SupportedCurrenciesCacheKey,
            cacheTtl,
            FetchSupportedCurrenciesFromApiAsync,
            cancellationToken);
    }

    public async Task<ExchangeRates> GetLatestRatesAsync(string baseCurrency, CancellationToken cancellationToken = default)
    {
        var normalizedBase = baseCurrency.ToUpperInvariant();
        var cacheKey = $"provider:frankfurter:latest:{normalizedBase}";
        var cacheTtl = TimeSpan.FromMinutes(Math.Max(1, _options.Cache.LatestRatesTtlMinutes));

        return await _cacheService.GetOrCreateAsync(
            cacheKey,
            cacheTtl,
            ct => FetchLatestRatesFromApiAsync(normalizedBase, ct),
            cancellationToken);
    }

    public async Task<IReadOnlyList<ExchangeRates>> GetHistoricalRatesAsync(
        string baseCurrency,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        var normalizedBase = baseCurrency.ToUpperInvariant();
        var cacheKey = $"provider:frankfurter:history:{normalizedBase}:{startDate:yyyy-MM-dd}:{endDate:yyyy-MM-dd}";
        var cacheTtl = TimeSpan.FromMinutes(Math.Max(1, _options.Cache.HistoryRatesTtlMinutes));

        return await _cacheService.GetOrCreateAsync(
            cacheKey,
            cacheTtl,
            ct => FetchHistoricalRatesFromApiAsync(normalizedBase, startDate, endDate, ct),
            cancellationToken);
    }

    private async Task<ExchangeRates> FetchLatestRatesFromApiAsync(string normalizedBase, CancellationToken cancellationToken)
    {
        var endpoint = $"latest?base={Uri.EscapeDataString(normalizedBase)}";

        using var response = await _httpClient.GetAsync(endpoint, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var payload = await JsonSerializer.DeserializeAsync<FrankfurterLatestResponse>(stream, _jsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Frankfurter response was empty.");

        if (!DateOnly.TryParse(payload.Date, out var rateDate))
        {
            throw new InvalidOperationException("Frankfurter response date was invalid.");
        }

        return new ExchangeRates
        {
            BaseCurrency = payload.Base,
            Date = rateDate,
            Rates = payload.Rates
        };
    }

    private async Task<IReadOnlyDictionary<string, string>> FetchSupportedCurrenciesFromApiAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync("currencies", cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var payload = await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(stream, _jsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Frankfurter currencies response was empty.");

        return payload;
    }

    private async Task<IReadOnlyList<ExchangeRates>> FetchHistoricalRatesFromApiAsync(
        string normalizedBase,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken)
    {
        var endpoint =
            $"{startDate:yyyy-MM-dd}..{endDate:yyyy-MM-dd}?base={Uri.EscapeDataString(normalizedBase)}";

        using var response = await _httpClient.GetAsync(endpoint, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var payload = await JsonSerializer.DeserializeAsync<FrankfurterHistoryResponse>(stream, _jsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Frankfurter history response was empty.");

        var history = new List<ExchangeRates>();
        foreach (var (dateString, rates) in payload.Rates)
        {
            if (!DateOnly.TryParse(dateString, out var date))
            {
                throw new InvalidOperationException("Frankfurter history contains an invalid date.");
            }

            history.Add(new ExchangeRates
            {
                BaseCurrency = payload.Base,
                Date = date,
                Rates = rates
            });
        }

        return history;
    }

    private sealed class FrankfurterLatestResponse
    {
        public decimal Amount { get; init; }
        public required string Base { get; init; }
        public required string Date { get; init; }
        public required Dictionary<string, decimal> Rates { get; init; }
    }

    private sealed class FrankfurterHistoryResponse
    {
        public decimal Amount { get; init; }
        public required string Base { get; init; }
        public required Dictionary<string, Dictionary<string, decimal>> Rates { get; init; }
    }
}
