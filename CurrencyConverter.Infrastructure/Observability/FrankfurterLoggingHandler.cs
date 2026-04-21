using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CurrencyConverter.Infrastructure.Observability;

public sealed class FrankfurterLoggingHandler : DelegatingHandler
{
    private const string CorrelationIdHeaderName = "X-Correlation-ID";

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<FrankfurterLoggingHandler> _logger;

    public FrankfurterLoggingHandler(
        IHttpContextAccessor httpContextAccessor,
        ILogger<FrankfurterLoggingHandler> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var correlationId = _httpContextAccessor.HttpContext?.TraceIdentifier;
        if (!string.IsNullOrWhiteSpace(correlationId) && !request.Headers.Contains(CorrelationIdHeaderName))
        {
            request.Headers.Add(CorrelationIdHeaderName, correlationId);
        }

        var startedAt = Stopwatch.GetTimestamp();

        try
        {
            var response = await base.SendAsync(request, cancellationToken);
            var elapsedMs = Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;

            _logger.LogInformation(
                "Frankfurter call {Method} {Url} responded {StatusCode} in {ResponseTimeMs} ms (CorrelationId: {CorrelationId})",
                request.Method.Method,
                request.RequestUri?.ToString(),
                (int)response.StatusCode,
                Math.Round(elapsedMs, 2),
                correlationId ?? "none");

            return response;
        }
        catch (Exception ex)
        {
            var elapsedMs = Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;

            _logger.LogError(
                ex,
                "Frankfurter call {Method} {Url} failed in {ResponseTimeMs} ms (CorrelationId: {CorrelationId})",
                request.Method.Method,
                request.RequestUri?.ToString(),
                Math.Round(elapsedMs, 2),
                correlationId ?? "none");

            throw;
        }
    }
}
