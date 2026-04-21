using Asp.Versioning;
using CurrencyConverter.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CurrencyConverter.Api.Controllers.V1;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v1/[controller]")]
[Authorize(Policy = "UserOrAdmin")]
[EnableRateLimiting("api")]
public sealed class RatesController : ControllerBase
{
    private readonly IRatesService _ratesService;

    public RatesController(IRatesService ratesService)
    {
        _ratesService = ratesService;
    }

    [HttpGet("currencies")]
    public async Task<IActionResult> GetSupportedCurrencies(CancellationToken cancellationToken = default)
    {
        var response = await _ratesService.GetSupportedCurrenciesAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("latest")]
    public async Task<IActionResult> GetLatest([FromQuery(Name = "base")] string baseCurrency = "EUR", CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _ratesService.GetLatestRatesAsync(baseCurrency, cancellationToken);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("convert")]
    public async Task<IActionResult> Convert([FromQuery] string from, [FromQuery] string to, [FromQuery] decimal amount, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _ratesService.ConvertAsync(from, to, amount, cancellationToken);
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery(Name = "base")] string baseCurrency, [FromQuery] DateOnly startDate, [FromQuery] DateOnly endDate, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _ratesService.GetHistoryAsync(baseCurrency, startDate, endDate, page, pageSize, cancellationToken);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
