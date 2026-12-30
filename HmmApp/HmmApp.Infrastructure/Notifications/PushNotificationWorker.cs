using System.Net;
using System.Text.Json;
using HmmApp.Application.Common.Interfaces;
using HmmApp.Application.Common.Models;
using HmmApp.Infrastructure.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WebPush;
using EntityPushSubscription = HmmApp.Domain.Entities.PushSubscription;
using WebPushSubscription = WebPush.PushSubscription;

namespace HmmApp.Infrastructure.Notifications;

public sealed class PushNotificationWorker : BackgroundService
{
    private const int MaxRetries = 2;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IPushNotificationQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptionsMonitor<WebPushOptions> _optionsMonitor;
    private readonly ILogger<PushNotificationWorker> _logger;
    private int _notConfiguredWarningLogged;

    public PushNotificationWorker(
        IPushNotificationQueue queue,
        IServiceScopeFactory scopeFactory,
        IOptionsMonitor<WebPushOptions> optionsMonitor,
        ILogger<PushNotificationWorker> logger)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _optionsMonitor = optionsMonitor;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in _queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                await ProcessJobAsync(job, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado procesando job de notificación push para userId={UserId}.", job.UserId);
            }
        }
    }

    private async Task ProcessJobAsync(PushNotificationJob job, CancellationToken cancellationToken)
    {
        var options = _optionsMonitor.CurrentValue;
        if (!options.IsConfigured)
        {
            if (Interlocked.Exchange(ref _notConfiguredWarningLogged, 1) == 0)
            {
                _logger.LogWarning(
                    "WebPush no está configurado (WebPush:PublicKey / WebPush:PrivateKey vacíos). Los envíos push se omitirán.");
            }
            return;
        }

        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IHmmDbContext>();

        var subscriptions = await dbContext.PushSubscriptions
            .Where(s => s.UserId == job.UserId)
            .ToListAsync(cancellationToken);

        if (subscriptions.Count == 0)
        {
            return;
        }

        var payloadJson = BuildSwPushPayload(job.Payload);
        var vapidDetails = new VapidDetails(options.Subject, options.PublicKey, options.PrivateKey);
        var client = new WebPushClient();
        var hasChanges = false;

        foreach (var subscription in subscriptions)
        {
            var result = await SendWithRetryAsync(client, subscription, payloadJson, vapidDetails, cancellationToken);
            switch (result)
            {
                case SendOutcome.Sent:
                    subscription.LastUsedAt = DateTimeOffset.UtcNow;
                    hasChanges = true;
                    break;
                case SendOutcome.Expired:
                    dbContext.PushSubscriptions.Remove(subscription);
                    hasChanges = true;
                    _logger.LogInformation(
                        "Suscripción push expirada eliminada (subscriptionId={SubscriptionId}, userId={UserId}).",
                        subscription.Id,
                        subscription.UserId);
                    break;
                case SendOutcome.Failed:
                    break;
            }
        }

        if (hasChanges)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task<SendOutcome> SendWithRetryAsync(
        WebPushClient client,
        EntityPushSubscription subscription,
        string payloadJson,
        VapidDetails vapidDetails,
        CancellationToken cancellationToken)
    {
        var webPushSubscription = new WebPushSubscription(
            subscription.Endpoint,
            subscription.P256dh,
            subscription.Auth);

        for (var attempt = 0; attempt <= MaxRetries; attempt++)
        {
            try
            {
                await client.SendNotificationAsync(webPushSubscription, payloadJson, vapidDetails, cancellationToken);
                return SendOutcome.Sent;
            }
            catch (WebPushException ex) when (ex.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Gone)
            {
                return SendOutcome.Expired;
            }
            catch (WebPushException ex) when ((int)ex.StatusCode >= 500 && attempt < MaxRetries)
            {
                _logger.LogWarning(
                    "Error transitorio WebPush (status={StatusCode}, subscriptionId={SubscriptionId}, intento={Attempt}). Reintentando...",
                    (int)ex.StatusCode,
                    subscription.Id,
                    attempt + 1);
                await Task.Delay(TimeSpan.FromMilliseconds(250 * (attempt + 1)), cancellationToken);
            }
            catch (HttpRequestException ex) when (attempt < MaxRetries)
            {
                _logger.LogWarning(
                    ex,
                    "Error de red enviando WebPush (subscriptionId={SubscriptionId}, intento={Attempt}). Reintentando...",
                    subscription.Id,
                    attempt + 1);
                await Task.Delay(TimeSpan.FromMilliseconds(250 * (attempt + 1)), cancellationToken);
            }
            catch (WebPushException ex)
            {
                _logger.LogWarning(
                    "Error enviando WebPush (status={StatusCode}, subscriptionId={SubscriptionId}).",
                    (int)ex.StatusCode,
                    subscription.Id);
                return SendOutcome.Failed;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Error de red definitivo enviando WebPush (subscriptionId={SubscriptionId}).",
                    subscription.Id);
                return SendOutcome.Failed;
            }
        }

        return SendOutcome.Failed;
    }

    private static string BuildSwPushPayload(NotificationPayload payload)
    {
        var route = SanitizeRoute(payload.Route);

        var envelope = new
        {
            notification = new
            {
                title = payload.Title,
                body = payload.Body,
                icon = "/icons/icon-192x192.png",
                badge = "/icons/icon-72x72.png",
                data = new
                {
                    onActionClick = new
                    {
                        @default = new
                        {
                            operation = "navigateLastFocusedOrOpen",
                            url = route
                        }
                    },
                    route
                }
            }
        };

        return JsonSerializer.Serialize(envelope, JsonOptions);
    }

    private static string SanitizeRoute(string? route)
    {
        if (string.IsNullOrWhiteSpace(route))
        {
            return "/home";
        }

        var trimmed = route.Trim();
        return trimmed.StartsWith('/') ? trimmed : $"/{trimmed}";
    }

    private enum SendOutcome
    {
        Sent,
        Expired,
        Failed
    }
}
