using HmmApp.Api.Hubs;
using HmmApp.Application.Common.Interfaces;
using HmmApp.Application.Common.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace HmmApp.Api.Services;

public sealed class RealtimeNotificationService : IRealtimeNotificationService
{
    private const string NotificationReceivedEvent = "notificationReceived";
    private const string DataChangedEvent = "dataChanged";

    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly INotificationPresenceTracker _presenceTracker;
    private readonly IPushNotificationQueue _pushQueue;
    private readonly IHmmDbContext _dbContext;

    public RealtimeNotificationService(
        IHubContext<NotificationHub> hubContext,
        INotificationPresenceTracker presenceTracker,
        IPushNotificationQueue pushQueue,
        IHmmDbContext dbContext)
    {
        _hubContext = hubContext;
        _presenceTracker = presenceTracker;
        _pushQueue = pushQueue;
        _dbContext = dbContext;
    }

    public async Task<NotificationDispatchResult> NotifyUserAsync(
        long userId,
        NotificationPayload payload,
        bool forcePush = false,
        CancellationToken ct = default)
    {
        var hasVisibleConnection = _presenceTracker.HasVisibleConnection(userId);
        if (!forcePush && hasVisibleConnection)
        {
            await _hubContext.Clients
                .Group(NotificationHub.UserGroup(userId))
                .SendAsync(
                    NotificationReceivedEvent,
                    new
                    {
                        title = payload.Title,
                        body = payload.Body,
                        route = payload.Route,
                        type = payload.Type,
                        createdAt = payload.CreatedAt
                    },
                    ct);

            return new NotificationDispatchResult(Queued: false, ViaSignalR: true);
        }

        var queued = _pushQueue.TryEnqueue(new PushNotificationJob(userId, payload));
        return new NotificationDispatchResult(Queued: queued, ViaSignalR: false);
    }

    public async Task NotifyHomeChangedAsync(
        long homeId,
        string scope,
        long? excludeUserId = null,
        CancellationToken ct = default)
    {
        var data = new
        {
            scope,
            homeId
        };

        if (excludeUserId is null)
        {
            await _hubContext.Clients
                .Group(NotificationHub.HomeGroup(homeId))
                .SendAsync(DataChangedEvent, data, ct);
            return;
        }

        var memberUserIds = await _dbContext.HomeUsers
            .AsNoTracking()
            .Where(hu => hu.HomeId == homeId && hu.UserId != excludeUserId.Value)
            .Select(hu => hu.UserId)
            .ToListAsync(ct);

        if (memberUserIds.Count == 0)
        {
            return;
        }

        var groups = memberUserIds.Select(NotificationHub.UserGroup).ToList();
        await _hubContext.Clients
            .Groups(groups)
            .SendAsync(DataChangedEvent, data, ct);
    }
}
