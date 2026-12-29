using HmmApp.Infrastructure.Exceptions;
using HmmApp.Infrastructure.Services.Interfaces;

namespace HmmApp.Infrastructure.Services;

public sealed class LocalAvatarStorageService : IAvatarStorageService
{
    private const long MaxFileSizeBytes = 2 * 1024 * 1024;
    private const string RelativeFolder = "uploads/avatars";

    private readonly string _storageRoot;

    public LocalAvatarStorageService(string webRootPath)
    {
        _storageRoot = Path.Combine(webRootPath, "uploads", "avatars");
    }

    public async Task<string> SaveAvatarAsync(
        long userId,
        Stream content,
        string contentType,
        long contentLength,
        string publicBaseUrl,
        CancellationToken cancellationToken)
    {
        if (contentLength <= 0 || contentLength > MaxFileSizeBytes)
        {
            throw new InvalidAvatarFileException("El archivo debe tener un tamaño mayor que 0 y como máximo 2 MB.");
        }

        var normalizedType = (contentType ?? string.Empty).Trim().ToLowerInvariant();
        if (normalizedType is not ("image/png" or "image/jpeg" or "image/webp"))
        {
            throw new InvalidAvatarFileException("Solo se permiten imágenes PNG, JPEG o WebP.");
        }

        await using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);

        if (buffer.Length == 0 || buffer.Length > MaxFileSizeBytes)
        {
            throw new InvalidAvatarFileException("El archivo debe tener un tamaño mayor que 0 y como máximo 2 MB.");
        }

        var bytes = buffer.ToArray();
        var extension = DetectAndVerifyExtension(bytes, normalizedType);
        if (extension is null)
        {
            throw new InvalidAvatarFileException("El contenido del archivo no coincide con un formato de imagen permitido (PNG, JPEG o WebP).");
        }

        Directory.CreateDirectory(_storageRoot);

        var fileName = $"{userId}-{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(_storageRoot, fileName);
        await File.WriteAllBytesAsync(fullPath, bytes, cancellationToken);

        var trimmedBase = publicBaseUrl.TrimEnd('/');
        return $"{trimmedBase}/{RelativeFolder}/{fileName}";
    }

    public Task DeleteAvatarAsync(string? avatarUrl, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(avatarUrl))
        {
            return Task.CompletedTask;
        }

        var marker = $"/{RelativeFolder}/";
        var idx = avatarUrl.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (idx < 0)
        {
            return Task.CompletedTask;
        }

        var fileName = Path.GetFileName(avatarUrl[(idx + marker.Length)..]);
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return Task.CompletedTask;
        }

        var fullPath = Path.Combine(_storageRoot, fileName);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    private static string? DetectAndVerifyExtension(byte[] bytes, string contentType)
    {
        if (bytes.Length >= 8 &&
            bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47 &&
            bytes[4] == 0x0D && bytes[5] == 0x0A && bytes[6] == 0x1A && bytes[7] == 0x0A &&
            contentType == "image/png")
        {
            return ".png";
        }

        if (bytes.Length >= 3 &&
            bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF &&
            contentType == "image/jpeg")
        {
            return ".jpg";
        }

        if (bytes.Length >= 12 &&
            bytes[0] == 'R' && bytes[1] == 'I' && bytes[2] == 'F' && bytes[3] == 'F' &&
            bytes[8] == 'W' && bytes[9] == 'E' && bytes[10] == 'B' && bytes[11] == 'P' &&
            contentType == "image/webp")
        {
            return ".webp";
        }

        return null;
    }
}
