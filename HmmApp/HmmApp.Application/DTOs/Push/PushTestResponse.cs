namespace HmmApp.Application.DTOs.Push;

public sealed record PushTestResponse(
    bool Queued,
    bool ViaSignalR);
