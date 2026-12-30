using System;
using System.Collections.Generic;

namespace HmmApp.Domain.Entities;

public partial class User
{
    public long Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = string.Empty;

    public string? AvatarUrl { get; set; }

    public virtual Economy? Economy { get; set; }

    public virtual ICollection<HomeTask> HomeTasks { get; set; } = new List<HomeTask>();

    public virtual ICollection<HomeTask> CreatedTasks { get; set; } = new List<HomeTask>();

    public virtual ICollection<HomeUser> HomeUsers { get; set; } = new List<HomeUser>();

    public virtual ICollection<PushSubscription> PushSubscriptions { get; set; } = new List<PushSubscription>();
}
