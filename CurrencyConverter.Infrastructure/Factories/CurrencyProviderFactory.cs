using CurrencyConverter.Application.Interfaces;

namespace CurrencyConverter.Infrastructure.Factories;

public sealed class CurrencyProviderFactory : ICurrencyProviderFactory
{
    private readonly IReadOnlyDictionary<string, ICurrencyProvider> _providers;

    public CurrencyProviderFactory(IEnumerable<ICurrencyProvider> providers)
    {
        _providers = providers.ToDictionary(provider => provider.ProviderKey, StringComparer.OrdinalIgnoreCase);
    }

    public ICurrencyProvider GetProvider(string providerKey)
    {
        if (_providers.TryGetValue(providerKey, out var provider))
        {
            return provider;
        }

        throw new KeyNotFoundException($"No currency provider is registered with key '{providerKey}'.");
    }
}
