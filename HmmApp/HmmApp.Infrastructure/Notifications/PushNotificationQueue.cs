using System.Threading.Channels;
using HmmApp.Application.Common.Interfaces;
using HmmApp.Application.Common.Models;

namespace HmmApp.Infrastructure.Notifications;

public sealed class PushNotificationQueue : IPushNotificationQueue
{
    private const int DefaultCapacity = 500;
    private readonly Channel<PushNotificationJob> _channel;

    public PushNotificationQueue()
    {
        var options = new BoundedChannelOptions(DefaultCapacity)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = false
        };

        _channel = Channel.CreateBounded<PushNotificationJob>(options);
    }

    public bool TryEnqueue(PushNotificationJob job) =>
        _channel.Writer.TryWrite(job);

    public ValueTask EnqueueAsync(PushNotificationJob job, CancellationToken cancellationToken = default) =>
        _channel.Writer.WriteAsync(job, cancellationToken);

    public IAsyncEnumerable<PushNotificationJob> ReadAllAsync(CancellationToken cancellationToken = default) =>
        _channel.Reader.ReadAllAsync(cancellationToken);
}
