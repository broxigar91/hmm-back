using System.Security.Claims;
using HmmApp.Application.Common.Models;
using HmmApp.Domain.Entities;

namespace HmmApp.Application.Common.Interfaces;

public interface IJwtTokenService
{
    JwtTokenResult GenerateToken(User user);

    ClaimsPrincipal? ValidateToken(string token);
}
