namespace CurrencyConverter.Application.DTOs;

public sealed class SupportedCurrenciesResponseDto
{
    public required IReadOnlyList<SupportedCurrencyDto> Currencies { get; init; }
}

public sealed class SupportedCurrencyDto
{
    public required string Code { get; init; }
    public required string Name { get; init; }
}
