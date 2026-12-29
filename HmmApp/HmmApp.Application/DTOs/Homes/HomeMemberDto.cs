namespace HmmApp.Application.DTOs.Homes;

public sealed record HomeMemberDto(
    long UserId,
    string FirstName,
    string LastName,
    string Email,
    string? AvatarUrl);
