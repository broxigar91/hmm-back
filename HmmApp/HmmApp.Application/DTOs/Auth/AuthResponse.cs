using HmmApp.Application.DTOs.Profile;

namespace HmmApp.Application.DTOs.Auth;

public sealed record AuthResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    UserDto User);
