namespace HmmApp.Application.DTOs.Push;

public sealed record PushSubscribeRequest(
    string Endpoint,
    string P256dh,
    string Auth,
    string? DeviceLabel = null);
