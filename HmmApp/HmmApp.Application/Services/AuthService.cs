using HmmApp.Application.Common;
using HmmApp.Application.Common.Interfaces;
using HmmApp.Application.DTOs.Auth;
using HmmApp.Application.DTOs.Profile;
using HmmApp.Application.Services.Interfaces;
using HmmApp.Domain.Data;
using HmmApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HmmApp.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly HmmDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        HmmDbContext dbContext,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, List<string>>();
        var firstName = (request.FirstName ?? string.Empty).Trim();
        var lastName = (request.LastName ?? string.Empty).Trim();
        var email = ValidationHelper.NormalizeEmail(request.Email);
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrEmpty(firstName) || firstName.Length > 100)
        {
            ValidationHelper.AddError(errors, "firstName", "El nombre debe tener entre 1 y 100 caracteres.");
        }

        if (string.IsNullOrEmpty(lastName) || lastName.Length > 100)
        {
            ValidationHelper.AddError(errors, "lastName", "Los apellidos deben tener entre 1 y 100 caracteres.");
        }

        if (!ValidationHelper.IsValidEmail(email))
        {
            ValidationHelper.AddError(errors, "email", "El formato del email no es válido.");
        }

        if (!ValidationHelper.IsValidPassword(password))
        {
            ValidationHelper.AddError(errors, "password", "La contraseña debe tener entre 8 y 128 caracteres, con al menos 1 letra y 1 dígito.");
        }

        ValidationHelper.ThrowIfAny(errors);

        var emailExists = await _dbContext.Users
            .AnyAsync(u => u.Email.ToLower() == email, cancellationToken);

        if (emailExists)
        {
            throw AppException.Conflict(ErrorCodes.EmailAlreadyExists, "Ya existe un usuario registrado con ese email.");
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PasswordHash = _passwordHasher.Hash(password)
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var personalEconomy = new Economy
        {
            UserId = user.Id,
            HomeId = null
        };

        _dbContext.Economies.Add(personalEconomy);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        var tokenResult = _jwtTokenService.GenerateToken(user);
        return new AuthResponse(
            tokenResult.AccessToken,
            tokenResult.ExpiresAt,
            new UserDto(user.Id, user.FirstName, user.LastName, user.Email, user.AvatarUrl));
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, List<string>>();
        var email = ValidationHelper.NormalizeEmail(request.Email);
        var password = request.Password ?? string.Empty;

        if (!ValidationHelper.IsValidEmail(email))
        {
            ValidationHelper.AddError(errors, "email", "El formato del email no es válido.");
        }

        if (string.IsNullOrEmpty(password))
        {
            ValidationHelper.AddError(errors, "password", "La contraseña es obligatoria.");
        }

        ValidationHelper.ThrowIfAny(errors);

        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email, cancellationToken);

        if (user is null || string.IsNullOrEmpty(user.PasswordHash) || !_passwordHasher.Verify(password, user.PasswordHash))
        {
            throw AppException.Unauthorized(ErrorCodes.InvalidCredentials, "Credenciales inválidas.");
        }

        var tokenResult = _jwtTokenService.GenerateToken(user);
        return new AuthResponse(
            tokenResult.AccessToken,
            tokenResult.ExpiresAt,
            new UserDto(user.Id, user.FirstName, user.LastName, user.Email, user.AvatarUrl));
    }
}
