namespace HmmApp.Infrastructure.Models;

public sealed record JwtTokenResult(string AccessToken, DateTimeOffset ExpiresAt);
