using HmmApp.Application.DTOs.Profile;

namespace HmmApp.Application.Services.Interfaces;

public interface IProfileService
{
    Task<UserDto> GetProfileAsync(long userId, CancellationToken cancellationToken);

    Task<UserDto> UpdateProfileAsync(long userId, UpdateProfileRequest request, CancellationToken cancellationToken);

    Task ChangePasswordAsync(long userId, ChangePasswordRequest request, CancellationToken cancellationToken);

    Task<AvatarResponse> UploadAvatarAsync(
        long userId,
        Stream content,
        string contentType,
        long contentLength,
        string publicBaseUrl,
        CancellationToken cancellationToken);

    Task DeleteAvatarAsync(long userId, CancellationToken cancellationToken);
}
