namespace CurrencyConverter.Application.DTOs;

public sealed class LatestRatesResponseDto
{
    public required string BaseCurrency { get; init; }
    public required DateOnly Date { get; init; }
    public required IReadOnlyDictionary<string, decimal> Rates { get; init; }
}
