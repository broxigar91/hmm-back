using HmmApp.Api.Auth;
using HmmApp.Application.Common;
using HmmApp.Application.DTOs.Profile;
using HmmApp.Application.Services.Interfaces;

namespace HmmApp.Api.Endpoints;

public static class ProfileEndpoints
{
    public static RouteGroupBuilder MapProfileEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/profile")
            .WithTags("Profile")
            .RequireAuthorization();

        group.MapGet("/", async (
            HttpContext httpContext,
            IProfileService profileService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var profile = await profileService.GetProfileAsync(userId, cancellationToken);
            return Results.Ok(profile);
        })
        .Produces<UserDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapPut("/", async (
            UpdateProfileRequest request,
            HttpContext httpContext,
            IProfileService profileService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var profile = await profileService.UpdateProfileAsync(userId, request, cancellationToken);
            return Results.Ok(profile);
        })
        .Produces<UserDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapPut("/password", async (
            ChangePasswordRequest request,
            HttpContext httpContext,
            IProfileService profileService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            await profileService.ChangePasswordAsync(userId, request, cancellationToken);
            return Results.NoContent();
        })
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapPost("/avatar", async (
            IFormFile? file,
            HttpContext httpContext,
            IProfileService profileService,
            CancellationToken cancellationToken) =>
        {
            if (file is null || file.Length == 0)
            {
                throw AppException.BadRequest(
                    ErrorCodes.InvalidAvatarFile,
                    "Invalid Avatar File",
                    "Debe proporcionar un archivo de imagen en el campo 'file'.");
            }

            var userId = httpContext.User.GetUserId();
            var publicBaseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";

            await using var stream = file.OpenReadStream();
            var response = await profileService.UploadAvatarAsync(
                userId,
                stream,
                file.ContentType,
                file.Length,
                publicBaseUrl,
                cancellationToken);

            return Results.Ok(response);
        })
        .DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data")
        .Produces<AvatarResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapDelete("/avatar", async (
            HttpContext httpContext,
            IProfileService profileService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            await profileService.DeleteAvatarAsync(userId, cancellationToken);
            return Results.NoContent();
        })
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        return api;
    }
}
