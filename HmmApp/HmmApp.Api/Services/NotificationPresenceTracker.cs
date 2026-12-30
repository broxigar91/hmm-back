using System.Collections.Concurrent;
using HmmApp.Application.Common.Interfaces;

namespace HmmApp.Api.Services;

public sealed class NotificationPresenceTracker : INotificationPresenceTracker
{
    private readonly ConcurrentDictionary<long, ConcurrentDictionary<string, bool>> _connections = new();

    public void AddConnection(long userId, string connectionId, bool isVisible = true)
    {
        var userConnections = _connections.GetOrAdd(userId, _ => new ConcurrentDictionary<string, bool>());
        userConnections[connectionId] = isVisible;
    }

    public void RemoveConnection(long userId, string connectionId)
    {
        if (!_connections.TryGetValue(userId, out var userConnections))
        {
            return;
        }

        userConnections.TryRemove(connectionId, out _);
        if (userConnections.IsEmpty)
        {
            _connections.TryRemove(userId, out _);
        }
    }

    public void SetVisibility(long userId, string connectionId, bool isVisible)
    {
        if (_connections.TryGetValue(userId, out var userConnections) &&
            userConnections.ContainsKey(connectionId))
        {
            userConnections[connectionId] = isVisible;
        }
    }

    public bool HasVisibleConnection(long userId)
    {
        if (!_connections.TryGetValue(userId, out var userConnections))
        {
            return false;
        }

        return userConnections.Values.Any(visible => visible);
    }

    public bool HasAnyConnection(long userId)
    {
        return _connections.TryGetValue(userId, out var userConnections) && !userConnections.IsEmpty;
    }
}
