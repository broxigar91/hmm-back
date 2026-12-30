using HmmApp.Application.Common.Models;

namespace HmmApp.Application.Common.Interfaces;

public interface IPushNotificationQueue
{
    bool TryEnqueue(PushNotificationJob job);
    ValueTask EnqueueAsync(PushNotificationJob job, CancellationToken cancellationToken = default);
    IAsyncEnumerable<PushNotificationJob> ReadAllAsync(CancellationToken cancellationToken = default);
}
