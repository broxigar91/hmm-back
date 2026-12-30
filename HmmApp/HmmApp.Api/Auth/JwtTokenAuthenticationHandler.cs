using System.Text.Encodings.Web;
using HmmApp.Api.Errors;
using HmmApp.Application.Common;
using HmmApp.Infrastructure.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace HmmApp.Api.Auth;

public sealed class JwtTokenAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "Bearer";

    private readonly IJwtTokenService _jwtTokenService;

    public JwtTokenAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IJwtTokenService jwtTokenService)
        : base(options, logger, encoder)
    {
        _jwtTokenService = jwtTokenService;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string? token = null;

        if (Request.Headers.TryGetValue("Authorization", out var authorizationHeader))
        {
            var headerValue = authorizationHeader.ToString();
            if (!headerValue.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(AuthenticateResult.Fail("Esquema de autorización inválido."));
            }

            token = headerValue["Bearer ".Length..].Trim();
            if (string.IsNullOrEmpty(token))
            {
                return Task.FromResult(AuthenticateResult.Fail("Token vacío."));
            }
        }
        else if (Request.Path.StartsWithSegments("/hubs/notifications") &&
                 Request.Query.TryGetValue("access_token", out var accessTokenQuery))
        {
            token = accessTokenQuery.ToString().Trim();
            if (string.IsNullOrEmpty(token))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }
        }
        else
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var principal = _jwtTokenService.ValidateToken(token);
        if (principal is null)
        {
            return Task.FromResult(AuthenticateResult.Fail("Token inválido o expirado."));
        }

        var ticket = new AuthenticationTicket(principal, SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties) =>
        ProblemDetailsResponseWriter.WriteAsync(
            Context,
            StatusCodes.Status401Unauthorized,
            "Unauthorized",
            "Token ausente, inválido o expirado.",
            ErrorCodes.Unauthorized);

    protected override Task HandleForbiddenAsync(AuthenticationProperties properties) =>
        ProblemDetailsResponseWriter.WriteAsync(
            Context,
            StatusCodes.Status403Forbidden,
            "Forbidden",
            "No tienes permisos para acceder a este recurso.",
            ErrorCodes.EconomyAccessDenied);
}
