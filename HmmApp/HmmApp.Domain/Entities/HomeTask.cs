using HmmApp.Domain.Enums;
using System;
using System.Collections.Generic;

namespace HmmApp.Domain.Entities;

public partial class HomeTask
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long HomeId { get; set; }

    public long? CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? Description { get; set; }

    public TaskType? Type { get; set; }

    public PriorityLevel? PriorityLevel { get; set; }

    public bool IsCompleted { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    public virtual Home Home { get; set; } = null!;

    public virtual HomeUser HomeUser { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual User? CreatedByUser { get; set; }
}
