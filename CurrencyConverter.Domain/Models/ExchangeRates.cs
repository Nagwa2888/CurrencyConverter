namespace CurrencyConverter.Domain.Models;

public sealed class ExchangeRates
{
    public required string BaseCurrency { get; init; }
    public required DateOnly Date { get; init; }
    public required IReadOnlyDictionary<string, decimal> Rates { get; init; }
}
