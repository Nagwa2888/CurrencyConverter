namespace CurrencyConverter.Infrastructure.Options;

public sealed class FrankfurterOptions
{
    public const string SectionName = "CurrencyProviders:Frankfurter";

    public string BaseUrl { get; init; } = "https://api.frankfurter.app/";
    public string ProviderKey { get; init; } = "frankfurter";
    public FrankfurterCacheOptions Cache { get; init; } = new();
    public FrankfurterResilienceOptions Resilience { get; init; } = new();
}

public sealed class FrankfurterCacheOptions
{
    public int LatestRatesTtlMinutes { get; init; } = 5;
    public int HistoryRatesTtlMinutes { get; init; } = 10;
}

public sealed class FrankfurterResilienceOptions
{
    public int RetryCount { get; init; } = 3;
    public int BaseDelaySeconds { get; init; } = 2;
    public int HandledEventsAllowedBeforeBreaking { get; init; } = 5;
    public int BreakDurationSeconds { get; init; } = 30;
}
