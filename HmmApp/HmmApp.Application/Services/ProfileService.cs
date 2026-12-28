using HmmApp.Application.Common;
using HmmApp.Application.Common.Interfaces;
using HmmApp.Application.DTOs.Profile;
using HmmApp.Application.Services.Interfaces;
using HmmApp.Domain.Data;
using Microsoft.EntityFrameworkCore;

namespace HmmApp.Application.Services;

public sealed class ProfileService : IProfileService
{
    private readonly HmmDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAvatarStorageService _avatarStorageService;

    public ProfileService(
        HmmDbContext dbContext,
        IPasswordHasher passwordHasher,
        IAvatarStorageService avatarStorageService)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _avatarStorageService = avatarStorageService;
    }

    public async Task<UserDto> GetProfileAsync(long userId, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Usuario no encontrado.");

        return new UserDto(user.Id, user.FirstName, user.LastName, user.Email, user.AvatarUrl);
    }

    public async Task<UserDto> UpdateProfileAsync(
        long userId,
        UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, List<string>>();
        var firstName = (request.FirstName ?? string.Empty).Trim();
        var lastName = (request.LastName ?? string.Empty).Trim();

        if (string.IsNullOrEmpty(firstName) || firstName.Length > 100)
        {
            ValidationHelper.AddError(errors, "firstName", "El nombre debe tener entre 1 y 100 caracteres.");
        }

        if (string.IsNullOrEmpty(lastName) || lastName.Length > 100)
        {
            ValidationHelper.AddError(errors, "lastName", "Los apellidos deben tener entre 1 y 100 caracteres.");
        }

        ValidationHelper.ThrowIfAny(errors);

        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Usuario no encontrado.");

        user.FirstName = firstName;
        user.LastName = lastName;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new UserDto(user.Id, user.FirstName, user.LastName, user.Email, user.AvatarUrl);
    }

    public async Task ChangePasswordAsync(
        long userId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Usuario no encontrado.");

        var currentPassword = request.CurrentPassword ?? string.Empty;
        var newPassword = request.NewPassword ?? string.Empty;

        if (!_passwordHasher.Verify(currentPassword, user.PasswordHash))
        {
            throw AppException.BadRequest(
                ErrorCodes.InvalidCurrentPassword,
                "Invalid Current Password",
                "La contraseña actual no es correcta.");
        }

        var errors = new Dictionary<string, List<string>>();
        if (!ValidationHelper.IsValidPassword(newPassword))
        {
            ValidationHelper.AddError(errors, "newPassword", "La nueva contraseña debe tener entre 8 y 128 caracteres, con al menos 1 letra y 1 dígito.");
        }
        else if (string.Equals(currentPassword, newPassword, StringComparison.Ordinal))
        {
            ValidationHelper.AddError(errors, "newPassword", "La nueva contraseña debe ser distinta de la actual.");
        }

        ValidationHelper.ThrowIfAny(errors);

        user.PasswordHash = _passwordHasher.Hash(newPassword);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<AvatarResponse> UploadAvatarAsync(
        long userId,
        Stream content,
        string contentType,
        long contentLength,
        string publicBaseUrl,
        CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Usuario no encontrado.");

        var oldAvatarUrl = user.AvatarUrl;
        var newAvatarUrl = await _avatarStorageService.SaveAvatarAsync(
            userId,
            content,
            contentType,
            contentLength,
            publicBaseUrl,
            cancellationToken);

        user.AvatarUrl = newAvatarUrl;
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _avatarStorageService.DeleteAvatarAsync(oldAvatarUrl, cancellationToken);

        return new AvatarResponse(newAvatarUrl);
    }

    public async Task DeleteAvatarAsync(long userId, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Usuario no encontrado.");

        var oldAvatarUrl = user.AvatarUrl;
        user.AvatarUrl = null;
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _avatarStorageService.DeleteAvatarAsync(oldAvatarUrl, cancellationToken);
    }
}
