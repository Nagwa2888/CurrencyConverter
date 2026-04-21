using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Application.Interfaces;

namespace CurrencyConverter.Application.Services;

public sealed class RatesService : IRatesService
{
    private const string DefaultProviderKey = "frankfurter";
    private static readonly HashSet<string> RestrictedCurrencies =
        ["TRY", "PLN", "THB", "MXN"];
    private const string RestrictedCurrencyMessage = "Currencies TRY, PLN, THB, and MXN are not supported.";

    private readonly ICurrencyProviderFactory _providerFactory;

    public RatesService(ICurrencyProviderFactory providerFactory)
    {
        _providerFactory = providerFactory;
    }

    public async Task<SupportedCurrenciesResponseDto> GetSupportedCurrenciesAsync(CancellationToken cancellationToken = default)
    {
        var provider = _providerFactory.GetProvider(DefaultProviderKey);
        var supportedCurrencies = await provider.GetSupportedCurrenciesAsync(cancellationToken);

        var currencies = supportedCurrencies
            .Where(entry => !RestrictedCurrencies.Contains(entry.Key))
            .OrderBy(entry => entry.Key, StringComparer.Ordinal)
            .Select(entry => new SupportedCurrencyDto
            {
                Code = entry.Key,
                Name = entry.Value
            })
            .ToList();

        return new SupportedCurrenciesResponseDto
        {
            Currencies = currencies
        };
    }

    public async Task<LatestRatesResponseDto> GetLatestRatesAsync(string baseCurrency, CancellationToken cancellationToken = default)
    {
        var normalizedBase = ValidateSupportedCurrencyCode(baseCurrency, nameof(baseCurrency));
        var provider = _providerFactory.GetProvider(DefaultProviderKey);
        var rates = await provider.GetLatestRatesAsync(normalizedBase, cancellationToken);

        return new LatestRatesResponseDto
        {
            BaseCurrency = rates.BaseCurrency,
            Date = rates.Date,
            Rates = rates.Rates
        };
    }

    public async Task<ConvertCurrencyResponseDto> ConvertAsync(string from, string to, decimal amount, CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }

        var normalizedFrom = ValidateSupportedCurrencyCode(from, nameof(from));
        var normalizedTo = ValidateSupportedCurrencyCode(to, nameof(to));

        var latest = await GetLatestRatesAsync(normalizedFrom, cancellationToken);

        if (!latest.Rates.TryGetValue(normalizedTo, out var rate))
        {
            throw new InvalidOperationException($"Target currency '{normalizedTo}' was not found in exchange rates.");
        }

        return new ConvertCurrencyResponseDto
        {
            From = normalizedFrom,
            To = normalizedTo,
            Amount = amount,
            Result = amount * rate
        };
    }

    public async Task<HistoricalRatesResponseDto> GetHistoryAsync(string baseCurrency, DateOnly startDate, DateOnly endDate, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var normalizedBase = ValidateSupportedCurrencyCode(baseCurrency, nameof(baseCurrency));

        if (endDate < startDate)
        {
            throw new ArgumentException("endDate must be greater than or equal to startDate.");
        }

        if (page < 1)
        {
            throw new ArgumentException("page must be greater than or equal to 1.");
        }

        if (pageSize < 1 || pageSize > 200)
        {
            throw new ArgumentException("pageSize must be between 1 and 200.");
        }

        var provider = _providerFactory.GetProvider(DefaultProviderKey);
        var fullHistory = (await provider.GetHistoricalRatesAsync(normalizedBase, startDate, endDate, cancellationToken))
            .OrderBy(rate => rate.Date)
            .ToList();

        var totalCount = fullHistory.Count;
        var items = fullHistory
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(rate => new DailyRateDto
            {
                Date = rate.Date,
                Rates = rate.Rates
            })
            .ToList();

        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        return new HistoricalRatesResponseDto
        {
            BaseCurrency = normalizedBase,
            StartDate = startDate,
            EndDate = endDate,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            Items = items
        };
    }

    private static string NormalizeCurrencyCode(string currencyCode, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(currencyCode))
        {
            throw new ArgumentException("Currency code is required.", parameterName);
        }

        return currencyCode.Trim().ToUpperInvariant();
    }

    private static string ValidateSupportedCurrencyCode(string currencyCode, string parameterName)
    {
        var normalizedCurrencyCode = NormalizeCurrencyCode(currencyCode, parameterName);

        if (RestrictedCurrencies.Contains(normalizedCurrencyCode))
        {
            throw new ArgumentException($"{RestrictedCurrencyMessage} Received '{normalizedCurrencyCode}'.", parameterName);
        }

        return normalizedCurrencyCode;
    }
}
