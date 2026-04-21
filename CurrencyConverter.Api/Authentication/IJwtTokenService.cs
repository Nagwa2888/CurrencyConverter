namespace CurrencyConverter.Api.Authentication;

public interface IJwtTokenService
{
    string CreateToken(AuthUserOption user);
}
