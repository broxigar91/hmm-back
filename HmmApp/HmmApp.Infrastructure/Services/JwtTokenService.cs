using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HmmApp.Domain.Entities;
using HmmApp.Infrastructure.Models;
using HmmApp.Infrastructure.Options;
using HmmApp.Infrastructure.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace HmmApp.Infrastructure.Services;

public sealed class JwtTokenService : IJwtTokenService
{
    private static readonly string EncodedHeader = Base64UrlEncode("""{"alg":"HS256","typ":"JWT"}"""u8.ToArray());

    private readonly JwtOptions _options;
    private readonly byte[] _keyBytes;

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
        if (string.IsNullOrWhiteSpace(_options.Key) || Encoding.UTF8.GetByteCount(_options.Key) < 32)
        {
            throw new InvalidOperationException("Jwt:Key debe configurarse con al menos 32 bytes (256 bits).");
        }

        _keyBytes = Encoding.UTF8.GetBytes(_options.Key);
    }

    public JwtTokenResult GenerateToken(User user)
    {
        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.AddMinutes(_options.ExpirationMinutes > 0 ? _options.ExpirationMinutes : 1440);

        var payload = new Dictionary<string, object?>
        {
            ["sub"] = user.Id.ToString(),
            ["email"] = user.Email,
            ["given_name"] = user.FirstName,
            ["family_name"] = user.LastName,
            ["iss"] = _options.Issuer,
            ["aud"] = _options.Audience,
            ["iat"] = now.ToUnixTimeSeconds(),
            ["nbf"] = now.ToUnixTimeSeconds(),
            ["exp"] = expiresAt.ToUnixTimeSeconds()
        };

        var encodedPayload = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(payload));
        var signingInput = $"{EncodedHeader}.{encodedPayload}";
        var signature = ComputeSignature(signingInput);

        return new JwtTokenResult($"{signingInput}.{signature}", expiresAt);
    }

    public ClaimsPrincipal? ValidateToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            return null;
        }

        var signingInput = $"{parts[0]}.{parts[1]}";
        var expectedSignature = ComputeSignature(signingInput);
        var actualBytes = Encoding.ASCII.GetBytes(parts[2]);
        var expectedBytes = Encoding.ASCII.GetBytes(expectedSignature);

        if (actualBytes.Length != expectedBytes.Length ||
            !CryptographicOperations.FixedTimeEquals(actualBytes, expectedBytes))
        {
            return null;
        }

        try
        {
            var headerJson = Base64UrlDecode(parts[0]);
            using var headerDoc = JsonDocument.Parse(headerJson);
            if (!headerDoc.RootElement.TryGetProperty("alg", out var algElement) ||
                !string.Equals(algElement.GetString(), "HS256", StringComparison.Ordinal))
            {
                return null;
            }

            var payloadJson = Base64UrlDecode(parts[1]);
            using var payloadDoc = JsonDocument.Parse(payloadJson);
            var root = payloadDoc.RootElement;

            var nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (!root.TryGetProperty("exp", out var expElement) || expElement.GetInt64() <= nowUnix)
            {
                return null;
            }

            if (root.TryGetProperty("nbf", out var nbfElement) && nbfElement.GetInt64() > nowUnix + 60)
            {
                return null;
            }

            if (!root.TryGetProperty("iss", out var issElement) ||
                !string.Equals(issElement.GetString(), _options.Issuer, StringComparison.Ordinal))
            {
                return null;
            }

            if (!root.TryGetProperty("aud", out var audElement) ||
                !string.Equals(audElement.GetString(), _options.Audience, StringComparison.Ordinal))
            {
                return null;
            }

            var sub = root.TryGetProperty("sub", out var subElement) ? subElement.GetString() : null;
            if (string.IsNullOrEmpty(sub))
            {
                return null;
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, sub),
                new("sub", sub)
            };

            if (root.TryGetProperty("email", out var emailElement) && emailElement.GetString() is { } email)
            {
                claims.Add(new Claim(ClaimTypes.Email, email));
            }

            if (root.TryGetProperty("given_name", out var givenElement) && givenElement.GetString() is { } given)
            {
                claims.Add(new Claim(ClaimTypes.GivenName, given));
            }

            if (root.TryGetProperty("family_name", out var familyElement) && familyElement.GetString() is { } family)
            {
                claims.Add(new Claim(ClaimTypes.Surname, family));
            }

            var identity = new ClaimsIdentity(claims, "Bearer");
            return new ClaimsPrincipal(identity);
        }
        catch (Exception ex) when (ex is FormatException or JsonException or InvalidOperationException)
        {
            return null;
        }
    }

    private string ComputeSignature(string signingInput)
    {
        var inputBytes = Encoding.ASCII.GetBytes(signingInput);
        var hash = HMACSHA256.HashData(_keyBytes, inputBytes);
        return Base64UrlEncode(hash);
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

    private static byte[] Base64UrlDecode(string input)
    {
        var padded = input.Replace('-', '+').Replace('_', '/');
        switch (padded.Length % 4)
        {
            case 2:
                padded += "==";
                break;
            case 3:
                padded += "=";
                break;
        }

        return Convert.FromBase64String(padded);
    }
}
