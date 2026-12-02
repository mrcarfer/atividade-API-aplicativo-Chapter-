using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ChapterApi.Models;
using Microsoft.IdentityModel.Tokens;

namespace ChapterApi.Services;

public interface ITokenService
{
    (string Token, DateTimeOffset ExpiresAt) CreateToken(Usuario usuario);
}

public sealed class TokenService(
    JwtSettings settings,
    ILogger<TokenService> logger) : ITokenService
{
    private readonly JwtSettings _settings = settings;

    public (string Token, DateTimeOffset ExpiresAt) CreateToken(Usuario usuario)
    {
        // Calcula emissão e expiração a partir do mesmo instante UTC.
        var issuedAtUtc = DateTime.UtcNow;
        var expiresAtUtc = issuedAtUtc.AddMinutes(_settings.ExpirationMinutes);

        if (expiresAtUtc <= issuedAtUtc)
            throw new InvalidOperationException(
                "A validade do JWT deve ser maior que zero. Confira Jwt:ExpirationMinutes.");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(
                JwtRegisteredClaimNames.Iat,
                new DateTimeOffset(issuedAtUtc).ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64)
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: issuedAtUtc,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(jwt);
        var expiresAt = new DateTimeOffset(expiresAtUtc, TimeSpan.Zero);

        logger.LogInformation(
            "JWT emitido para usuário {UsuarioId}. Emissão UTC: {IssuedAtUtc:O}; expiração UTC: {ExpiresAtUtc:O}; validade: {ExpirationMinutes} minutos.",
            usuario.Id,
            issuedAtUtc,
            expiresAtUtc,
            _settings.ExpirationMinutes);

        return (tokenString, expiresAt);
    }
}
