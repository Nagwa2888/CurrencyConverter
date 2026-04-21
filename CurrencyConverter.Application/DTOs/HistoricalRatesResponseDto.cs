namespace CurrencyConverter.Application.DTOs;

public sealed class HistoricalRatesResponseDto
{
    public required IReadOnlyList<DailyRateDto> Items { get; init; }
    public required string BaseCurrency { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages { get; init; }
}

public sealed class DailyRateDto
{
    public required DateOnly Date { get; init; }
    public required IReadOnlyDictionary<string, decimal> Rates { get; init; }
}
