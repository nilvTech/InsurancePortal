
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using InsureFlow.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

using SecurityClaim = System.Security.Claims.Claim;

namespace InsureFlow.Api.Security;

public sealed class JwtTokenGenerator(IConfiguration configuration)
{
    public (string Token, DateTime ExpiresAtUtc) Generate(User user)
    {
        var secret = configuration["Jwt:Secret"]
            ?? throw new InvalidOperationException(
                "JWT secret is not configured.");

        if (Encoding.UTF8.GetByteCount(secret) < 32)
        {
            throw new InvalidOperationException(
                "JWT secret must contain at least 32 bytes.");
        }

        var issuer = configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "JWT issuer is missing.");

        var audience = configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "JWT audience is missing.");

        var expirationHours =
            configuration.GetValue<int?>("Jwt:ExpirationHours") ?? 8;

        if (expirationHours <= 0 || expirationHours > 24)
        {
            throw new InvalidOperationException(
                "JWT expiration must be between 1 and 24 hours.");
        }

        var expiresAtUtc = DateTime.UtcNow.AddHours(expirationHours);

        SecurityClaim[] claims =
        [
            new SecurityClaim(
                JwtRegisteredClaimNames.Sub,
                user.ExternalId.ToString()),

            new SecurityClaim(
                JwtRegisteredClaimNames.UniqueName,
                user.Username),

            new SecurityClaim(
                JwtRegisteredClaimNames.Email,
                user.Email),

            new SecurityClaim(
                ClaimTypes.Role,
                user.Role.Name),

            new SecurityClaim(
                "tenant_id",
                user.TenantId.ToString())
        ];

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secret));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return (
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAtUtc);
    }
}
