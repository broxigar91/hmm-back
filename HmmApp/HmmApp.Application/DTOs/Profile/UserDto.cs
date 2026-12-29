namespace HmmApp.Application.DTOs.Profile;

public sealed record UserDto(
    long Id,
    string FirstName,
    string LastName,
    string Email,
    string? AvatarUrl);
