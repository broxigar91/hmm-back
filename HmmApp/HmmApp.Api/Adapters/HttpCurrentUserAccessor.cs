using HmmApp.Api.Auth;
using HmmApp.Application.Common;
using HmmApp.Application.Common.Interfaces;

namespace HmmApp.Api.Adapters;

public sealed class HttpCurrentUserAccessor : ICurrentUserAccessor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpCurrentUserAccessor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public long UserId
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User
                ?? throw AppException.Unauthorized(ErrorCodes.Unauthorized, "Token ausente, inválido o expirado.");

            return user.GetUserId();
        }
    }
}
