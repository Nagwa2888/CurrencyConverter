using Asp.Versioning;
using CurrencyConverter.Api.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace CurrencyConverter.Api.Controllers.V1;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v1/auth")]
[AllowAnonymous]
[EnableRateLimiting("auth")]
public sealed class AuthController : ControllerBase
{
    private readonly JwtOptions _jwtOptions;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthController(IOptions<JwtOptions> jwtOptions, IJwtTokenService jwtTokenService)
    {
        _jwtOptions = jwtOptions.Value;
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("token")]
    public IActionResult CreateToken([FromBody] LoginRequest request)
    {
        var user = _jwtOptions.Users.FirstOrDefault(candidate =>
            string.Equals(candidate.Username, request.Username, StringComparison.OrdinalIgnoreCase) &&
            candidate.Password == request.Password);

        if (user is null)
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }

        var token = _jwtTokenService.CreateToken(user);

        return Ok(new LoginResponse
        {
            AccessToken = token,
            TokenType = "Bearer",
            ExpiresIn = _jwtOptions.TokenExpirationMinutes * 60,
            Role = user.Role,
            ClientId = user.ClientId
        });
    }

    public sealed class LoginRequest
    {
        public string Username { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
    }

    public sealed class LoginResponse
    {
        public string AccessToken { get; init; } = string.Empty;
        public string TokenType { get; init; } = string.Empty;
        public int ExpiresIn { get; init; }
        public string Role { get; init; } = string.Empty;
        public string ClientId { get; init; } = string.Empty;
    }
}
