using HmmApp.Application.Common.Models;

namespace HmmApp.Application.Common.Interfaces;

public interface IRealtimeNotificationService
{
    Task<NotificationDispatchResult> NotifyUserAsync(
        long userId,
        NotificationPayload payload,
        bool forcePush = false,
        CancellationToken ct = default);

    Task NotifyHomeChangedAsync(
        long homeId,
        string scope,
        long? excludeUserId = null,
        CancellationToken ct = default);
}
