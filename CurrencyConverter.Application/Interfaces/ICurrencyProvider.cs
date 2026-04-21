using CurrencyConverter.Domain.Models;

namespace CurrencyConverter.Application.Interfaces;

public interface ICurrencyProvider
{
    string ProviderKey { get; }

    Task<IReadOnlyDictionary<string, string>> GetSupportedCurrenciesAsync(CancellationToken cancellationToken = default);
    Task<ExchangeRates> GetLatestRatesAsync(string baseCurrency, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExchangeRates>> GetHistoricalRatesAsync(
        string baseCurrency,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default);
}
