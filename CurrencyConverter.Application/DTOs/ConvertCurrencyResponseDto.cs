namespace CurrencyConverter.Application.DTOs;

public sealed class ConvertCurrencyResponseDto
{
    public required string From { get; init; }
    public required string To { get; init; }
    public decimal Amount { get; init; }
    public decimal Result { get; init; }
}
