using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using PatriotsSocial.Core.Services;

namespace PatriotsSocial.Infrastructure.Auth;

/// <summary>
/// Service for generating and managing JWT tokens for authentication
/// Implements RS256 signing with configurable expiration
/// </summary>
public class JwtTokenService : ITokenService
{
    private readonly string _issuer;
    private readonly string _audience;
    private readonly string _secretKey;
    private readonly int _expirationHours;

    /// <summary>
    /// Initialize JWT token service with configuration
    /// </summary>
    /// <param name="issuer">JWT issuer claim (typically API URL)</param>
    /// <param name="audience">JWT audience claim (typically client app URL)</param>
    /// <param name="secretKey">Secret key for HS256 signing (min 256 bits)</param>
    /// <param name="expirationHours">Token expiration in hours (default: 24)</param>
    public JwtTokenService(string issuer, string audience, string secretKey, int expirationHours = 24)
    {
        _issuer = issuer;
        _audience = audience;
        _secretKey = secretKey;
        _expirationHours = expirationHours;
    }

    /// <summary>
    /// Generate JWT token for authenticated user
    /// Includes standard claims: NameIdentifier, Name, Email, Sub, Jti, Iat
    /// </summary>
    /// <param name="userId">Unique user identifier</param>
    /// <param name="email">User email address</param>
    /// <param name="username">User username</param>
    /// <returns>Signed JWT token string</returns>
    public string GenerateToken(string userId, string email, string username)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Email, email),
            new Claim(JwtRegisteredClaimNames.Sub, userId),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim("username", username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(_expirationHours),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public bool ValidateToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));

        try
        {
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _issuer,
                ValidAudience = _audience,
                IssuerSigningKey = securityKey,
                ClockSkew = TimeSpan.Zero
            }, out _);

            return true;
        }
        catch
        {
            return false;
        }
    }
}
