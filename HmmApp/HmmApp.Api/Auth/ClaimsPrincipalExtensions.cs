using System.Security.Claims;
using HmmApp.Application.Common;

namespace HmmApp.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    public static long GetUserId(this ClaimsPrincipal user)
    {
        var rawId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        if (!long.TryParse(rawId, out var userId) || userId <= 0)
        {
            throw AppException.Unauthorized(ErrorCodes.Unauthorized, "Token ausente, inválido o expirado.");
        }

        return userId;
    }
}
