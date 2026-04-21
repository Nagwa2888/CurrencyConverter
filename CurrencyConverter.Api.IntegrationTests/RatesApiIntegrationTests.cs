using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace CurrencyConverter.Api.IntegrationTests;

public sealed class RatesApiIntegrationTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public RatesApiIntegrationTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task LatestEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();

        using var response = await client.GetAsync("/api/v1/rates/latest?base=EUR");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task SupportedCurrenciesEndpoint_WithUserToken_ReturnsExternalCurrenciesWithoutRestrictedCodes()
    {
        using var client = _factory.CreateClient();
        var token = await GetTokenAsync(client, "user", "User@123");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await client.GetAsync("/api/v1/rates/currencies");
        var body = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();
        using var jsonDocument = JsonDocument.Parse(body);
        var items = jsonDocument.RootElement.GetProperty("currencies");
        Assert.Contains(items.EnumerateArray(), item => item.GetProperty("code").GetString() == "EUR");
        Assert.Contains(items.EnumerateArray(), item => item.GetProperty("code").GetString() == "USD");
        Assert.DoesNotContain(items.EnumerateArray(), item => item.GetProperty("code").GetString() == "MXN");
        Assert.DoesNotContain(items.EnumerateArray(), item => item.GetProperty("code").GetString() == "THB");
    }

    [Fact]
    public async Task LatestEndpoint_WithUserToken_ReturnsExpectedPayload()
    {
        using var client = _factory.CreateClient();
        var token = await GetTokenAsync(client, "user", "User@123");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await client.GetAsync("/api/v1/rates/latest?base=EUR");
        var body = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();
        using var jsonDocument = JsonDocument.Parse(body);
        var root = jsonDocument.RootElement;
        Assert.Equal("EUR", root.GetProperty("baseCurrency").GetString());
        Assert.True(_factory.GetFrankfurterCallCount() > 0);
    }

    [Theory]
    [InlineData("TRY")]
    [InlineData("PLN")]
    [InlineData("THB")]
    [InlineData("MXN")]
    public async Task LatestEndpoint_WithRestrictedBaseCurrency_ReturnsBadRequest(string currency)
    {
        using var client = _factory.CreateClient();
        var token = await GetTokenAsync(client, "user", "User@123");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await client.GetAsync($"/api/v1/rates/latest?base={currency}");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Currencies TRY, PLN, THB, and MXN are not supported.", body);
        Assert.Contains(currency, body);
    }

    [Fact]
    public async Task HistoryEndpoint_WithUserToken_ReturnsPaginatedPayload()
    {
        using var client = _factory.CreateClient();
        var token = await GetTokenAsync(client, "user", "User@123");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await client.GetAsync("/api/v1/rates/history?base=EUR&startDate=2026-04-01&endDate=2026-04-03&page=1&pageSize=2");
        var body = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();
        using var jsonDocument = JsonDocument.Parse(body);
        var root = jsonDocument.RootElement;
        Assert.Equal(3, root.GetProperty("totalCount").GetInt32());
        Assert.Equal(2, root.GetProperty("totalPages").GetInt32());
        Assert.True(root.GetProperty("items").GetArrayLength() > 0);
    }

    [Fact]
    public async Task HistoryEndpoint_WithAdminToken_ReturnsPaginatedPayload()
    {
        using var client = _factory.CreateClient();
        var token = await GetTokenAsync(client, "admin", "Admin@123");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await client.GetAsync("/api/v1/rates/history?base=EUR&startDate=2026-04-01&endDate=2026-04-03&page=1&pageSize=2");
        var body = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();
        using var jsonDocument = JsonDocument.Parse(body);
        var root = jsonDocument.RootElement;
        Assert.Equal(3, root.GetProperty("totalCount").GetInt32());
        Assert.Equal(2, root.GetProperty("totalPages").GetInt32());
        Assert.True(root.GetProperty("items").GetArrayLength() > 0);
    }

    [Fact]
    public async Task HistoryEndpoint_WithRestrictedBaseCurrency_ReturnsBadRequest()
    {
        using var client = _factory.CreateClient();
        var token = await GetTokenAsync(client, "user", "User@123");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await client.GetAsync("/api/v1/rates/history?base=MXN&startDate=2026-04-01&endDate=2026-04-03&page=1&pageSize=2");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Currencies TRY, PLN, THB, and MXN are not supported.", body);
        Assert.Contains("MXN", body);
    }

    [Theory]
    [InlineData("TRY", "USD")]
    [InlineData("EUR", "PLN")]
    public async Task ConvertEndpoint_WithRestrictedCurrency_ReturnsBadRequest(string from, string to)
    {
        using var client = _factory.CreateClient();
        var token = await GetTokenAsync(client, "user", "User@123");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await client.GetAsync($"/api/v1/rates/convert?from={from}&to={to}&amount=100");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Currencies TRY, PLN, THB, and MXN are not supported.", body);
        Assert.Contains(from == "EUR" ? to : from, body);
    }

    private static async Task<string> GetTokenAsync(HttpClient client, string username, string password)
    {
        var payload = JsonSerializer.Serialize(new { username, password });
        using var content = new StringContent(payload, Encoding.UTF8, "application/json");

        using var response = await client.PostAsync("/api/v1/auth/token", content);
        var body = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();
        using var jsonDocument = JsonDocument.Parse(body);
        return jsonDocument.RootElement.GetProperty("accessToken").GetString()!;
    }
}
