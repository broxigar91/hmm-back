using HmmApp.Application.Common;
using HmmApp.Infrastructure.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace HmmApp.Api.Errors;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        switch (exception)
        {
            case AppException appEx:
                await ProblemDetailsResponseWriter.WriteAsync(
                    httpContext,
                    appEx.StatusCode,
                    appEx.Title,
                    appEx.Detail,
                    appEx.Code,
                    appEx.Errors,
                    cancellationToken);
                return true;

            case InvalidAvatarFileException avatarEx:
                await ProblemDetailsResponseWriter.WriteAsync(
                    httpContext,
                    StatusCodes.Status400BadRequest,
                    "Invalid Avatar File",
                    avatarEx.Message,
                    ErrorCodes.InvalidAvatarFile,
                    cancellationToken: cancellationToken);
                return true;

            case BadHttpRequestException badRequestEx:
                await ProblemDetailsResponseWriter.WriteAsync(
                    httpContext,
                    StatusCodes.Status400BadRequest,
                    "Validation Error",
                    badRequestEx.Message,
                    ErrorCodes.ValidationError,
                    cancellationToken: cancellationToken);
                return true;

            default:
                _logger.LogError(exception, "Error no controlado en {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
                var detail = _environment.IsDevelopment()
                    ? exception.Message
                    : "Se ha producido un error interno del servidor.";

                await ProblemDetailsResponseWriter.WriteAsync(
                    httpContext,
                    StatusCodes.Status500InternalServerError,
                    "Internal Server Error",
                    detail,
                    ErrorCodes.InternalError,
                    cancellationToken: cancellationToken);
                return true;
        }
    }
}
