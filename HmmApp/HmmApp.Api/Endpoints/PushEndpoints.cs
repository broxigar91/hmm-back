using System.Text.Json;
using HmmApp.Api.Auth;
using HmmApp.Api.Errors;
using HmmApp.Application.Common;
using HmmApp.Application.Common.Interfaces;
using HmmApp.Application.Common.Models;
using HmmApp.Application.DTOs.Push;
using HmmApp.Domain.Entities;
using HmmApp.Infrastructure.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HmmApp.Api.Endpoints;

public static class PushEndpoints
{
    private const int MaxDeviceLabelLength = 120;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static RouteGroupBuilder MapPushEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/push")
            .WithTags("Push")
            .RequireAuthorization();

        group.MapGet("/public-key", async (
            HttpContext httpContext,
            IOptionsMonitor<WebPushOptions> optionsMonitor) =>
        {
            var options = optionsMonitor.CurrentValue;
            if (string.IsNullOrWhiteSpace(options.PublicKey))
            {
                await ProblemDetailsResponseWriter.WriteAsync(
                    httpContext,
                    StatusCodes.Status503ServiceUnavailable,
                    "Push Not Configured",
                    "Las notificaciones push no están configuradas en el servidor.",
                    ErrorCodes.PushNotConfigured);
                return;
            }

            await Results.Ok(new PushPublicKeyResponse(options.PublicKey)).ExecuteAsync(httpContext);
        })
        .Produces<PushPublicKeyResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        group.MapPost("/subscribe", async (
            PushSubscribeRequest request,
            HttpContext httpContext,
            IHmmDbContext dbContext,
            CancellationToken cancellationToken) =>
        {
            var errors = new Dictionary<string, List<string>>();
            var endpoint = (request.Endpoint ?? string.Empty).Trim();
            var p256dh = (request.P256dh ?? string.Empty).Trim();
            var auth = (request.Auth ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(endpoint) || !Uri.TryCreate(endpoint, UriKind.Absolute, out _))
            {
                ValidationHelper.AddError(errors, "endpoint", "El endpoint de suscripción no es válido.");
            }

            if (string.IsNullOrWhiteSpace(p256dh))
            {
                ValidationHelper.AddError(errors, "p256dh", "La clave p256dh es obligatoria.");
            }

            if (string.IsNullOrWhiteSpace(auth))
            {
                ValidationHelper.AddError(errors, "auth", "La clave auth es obligatoria.");
            }

            ValidationHelper.ThrowIfAny(errors);

            var rawDeviceLabel = string.IsNullOrWhiteSpace(request.DeviceLabel)
                ? httpContext.Request.Headers.UserAgent.ToString()
                : request.DeviceLabel;
            var deviceLabel = NormalizeDeviceLabel(rawDeviceLabel);

            var userId = httpContext.User.GetUserId();

            var existing = await dbContext.PushSubscriptions
                .FirstOrDefaultAsync(s => s.Endpoint == endpoint, cancellationToken);

            if (existing is null)
            {
                existing = new PushSubscription
                {
                    UserId = userId,
                    Endpoint = endpoint,
                    P256dh = p256dh,
                    Auth = auth,
                    DeviceLabel = deviceLabel,
                    CreatedAt = DateTimeOffset.UtcNow
                };
                dbContext.PushSubscriptions.Add(existing);
            }
            else
            {
                existing.UserId = userId;
                existing.P256dh = p256dh;
                existing.Auth = auth;
                existing.DeviceLabel = deviceLabel;
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.Ok(new PushSubscriptionDto(
                existing.Id,
                existing.Endpoint,
                existing.DeviceLabel,
                existing.CreatedAt,
                existing.LastUsedAt));
        })
        .Produces<PushSubscriptionDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapDelete("/unsubscribe", async (
            HttpContext httpContext,
            IHmmDbContext dbContext,
            CancellationToken cancellationToken) =>
        {
            var endpoint = httpContext.Request.Query["endpoint"].ToString().Trim();

            if (string.IsNullOrWhiteSpace(endpoint) &&
                httpContext.Request.ContentLength is > 0)
            {
                try
                {
                    var body = await JsonSerializer.DeserializeAsync<PushUnsubscribeRequest>(
                        httpContext.Request.Body,
                        JsonOptions,
                        cancellationToken);
                    endpoint = (body?.Endpoint ?? string.Empty).Trim();
                }
                catch (JsonException)
                {
                    var errors = new Dictionary<string, List<string>>();
                    ValidationHelper.AddError(errors, "endpoint", "El cuerpo JSON no es válido.");
                    ValidationHelper.ThrowIfAny(errors);
                }
            }

            if (string.IsNullOrWhiteSpace(endpoint))
            {
                var errors = new Dictionary<string, List<string>>();
                ValidationHelper.AddError(errors, "endpoint", "Debe indicar el endpoint a eliminar.");
                ValidationHelper.ThrowIfAny(errors);
            }

            var userId = httpContext.User.GetUserId();

            var subscription = await dbContext.PushSubscriptions
                .FirstOrDefaultAsync(s => s.UserId == userId && s.Endpoint == endpoint, cancellationToken);

            if (subscription is not null)
            {
                dbContext.PushSubscriptions.Remove(subscription);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return Results.NoContent();
        })
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapPost("/test", async (
            bool? forcePush,
            HttpContext httpContext,
            IRealtimeNotificationService notificationService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var payload = new NotificationPayload(
                Title: "HMM — Prueba",
                Body: "Las notificaciones push están funcionando.",
                Route: "/profile",
                Type: "test",
                CreatedAt: DateTimeOffset.UtcNow);

            var result = await notificationService.NotifyUserAsync(
                userId,
                payload,
                forcePush: forcePush ?? false,
                ct: cancellationToken);

            return Results.Accepted(
                uri: null,
                value: new PushTestResponse(result.Queued, result.ViaSignalR));
        })
        .Produces<PushTestResponse>(StatusCodes.Status202Accepted)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        return api;
    }

    private static string? NormalizeDeviceLabel(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        var trimmed = raw.Trim();
        return trimmed.Length <= MaxDeviceLabelLength
            ? trimmed
            : trimmed[..MaxDeviceLabelLength];
    }
}
