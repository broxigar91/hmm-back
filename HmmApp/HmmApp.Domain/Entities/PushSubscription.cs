using System;

namespace HmmApp.Domain.Entities;

public partial class PushSubscription
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string Endpoint { get; set; } = null!;

    public string P256dh { get; set; } = null!;

    public string Auth { get; set; } = null!;

    public string? DeviceLabel { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? LastUsedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
