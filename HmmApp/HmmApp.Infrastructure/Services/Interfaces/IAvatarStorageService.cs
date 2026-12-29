namespace HmmApp.Infrastructure.Services.Interfaces;

public interface IAvatarStorageService
{
    Task<string> SaveAvatarAsync(
        long userId,
        Stream content,
        string contentType,
        long contentLength,
        string publicBaseUrl,
        CancellationToken cancellationToken);

    Task DeleteAvatarAsync(string? avatarUrl, CancellationToken cancellationToken);
}
