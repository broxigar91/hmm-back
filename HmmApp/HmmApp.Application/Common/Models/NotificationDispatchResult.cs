namespace HmmApp.Application.Common.Models;

public sealed record NotificationDispatchResult(
    bool Queued,
    bool ViaSignalR);
