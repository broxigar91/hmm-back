using System.Security.Claims;
using HmmApp.Application.Common.Interfaces;
using HmmApp.Application.Common.Models;
using HmmApp.Domain.Entities;
using InfraJwtTokenService = HmmApp.Infrastructure.Services.Interfaces.IJwtTokenService;

namespace HmmApp.Api.Adapters;

public sealed class JwtTokenServiceAdapter : IJwtTokenService
{
    private readonly InfraJwtTokenService _inner;

    public JwtTokenServiceAdapter(InfraJwtTokenService inner)
    {
        _inner = inner;
    }

    public JwtTokenResult GenerateToken(User user)
    {
        var result = _inner.GenerateToken(user);
        return new JwtTokenResult(result.AccessToken, result.ExpiresAt);
    }

    public ClaimsPrincipal? ValidateToken(string token) => _inner.ValidateToken(token);
}
