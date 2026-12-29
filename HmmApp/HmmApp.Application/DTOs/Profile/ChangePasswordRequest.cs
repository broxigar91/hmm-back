namespace HmmApp.Application.DTOs.Profile;

public sealed record ChangePasswordRequest(
    string? CurrentPassword,
    string? NewPassword);
