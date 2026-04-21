using CurrencyConverter.Application.DTOs;

namespace CurrencyConverter.Application.Interfaces;

public interface IRatesService
{
    Task<SupportedCurrenciesResponseDto> GetSupportedCurrenciesAsync(CancellationToken cancellationToken = default);
    Task<LatestRatesResponseDto> GetLatestRatesAsync(string baseCurrency, CancellationToken cancellationToken = default);
    Task<ConvertCurrencyResponseDto> ConvertAsync(string from, string to, decimal amount, CancellationToken cancellationToken = default);
    Task<HistoricalRatesResponseDto> GetHistoryAsync(string baseCurrency, DateOnly startDate, DateOnly endDate, int page, int pageSize, CancellationToken cancellationToken = default);
}
