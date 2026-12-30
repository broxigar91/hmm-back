namespace HmmApp.Application.Common.Interfaces;

public interface INotificationPresenceTracker
{
    void AddConnection(long userId, string connectionId, bool isVisible = true);
    void RemoveConnection(long userId, string connectionId);
    void SetVisibility(long userId, string connectionId, bool isVisible);
    bool HasVisibleConnection(long userId);
    bool HasAnyConnection(long userId);
}
