using HmmApp.Application.Common.Interfaces;
using InfraAvatarStorageService = HmmApp.Infrastructure.Services.Interfaces.IAvatarStorageService;

namespace HmmApp.Api.Adapters;

public sealed class AvatarStorageServiceAdapter : IAvatarStorageService
{
    private readonly InfraAvatarStorageService _inner;

    public AvatarStorageServiceAdapter(InfraAvatarStorageService inner)
    {
        _inner = inner;
    }

    public Task<string> SaveAvatarAsync(
        long userId,
        Stream content,
        string contentType,
        long contentLength,
        string publicBaseUrl,
        CancellationToken cancellationToken) =>
        _inner.SaveAvatarAsync(userId, content, contentType, contentLength, publicBaseUrl, cancellationToken);

    public Task DeleteAvatarAsync(string? avatarUrl, CancellationToken cancellationToken) =>
        _inner.DeleteAvatarAsync(avatarUrl, cancellationToken);
}
