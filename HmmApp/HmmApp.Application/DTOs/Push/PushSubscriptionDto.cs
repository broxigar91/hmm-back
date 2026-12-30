namespace HmmApp.Application.DTOs.Push;

public sealed record PushSubscriptionDto(
    long Id,
    string Endpoint,
    string? DeviceLabel,
    DateTimeOffset CreatedAt,
    DateTimeOffset? LastUsedAt);
