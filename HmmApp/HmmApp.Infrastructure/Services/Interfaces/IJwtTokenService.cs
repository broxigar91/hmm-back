using System.Security.Claims;
using HmmApp.Domain.Entities;
using HmmApp.Infrastructure.Models;

namespace HmmApp.Infrastructure.Services.Interfaces;

public interface IJwtTokenService
{
    JwtTokenResult GenerateToken(User user);

    ClaimsPrincipal? ValidateToken(string token);
}
