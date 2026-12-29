namespace HmmApp.Application.Common.Models;

public sealed record JwtTokenResult(string AccessToken, DateTimeOffset ExpiresAt);
