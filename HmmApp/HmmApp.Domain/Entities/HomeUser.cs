using System;
using System.Collections.Generic;

namespace HmmApp.Domain.Entities;

public partial class HomeUser
{
    public long HomeId { get; set; }

    public long UserId { get; set; }

    public virtual Home Home { get; set; } = null!;

    public virtual ICollection<HomeTask> HomeTasks { get; set; } = new List<HomeTask>();

    public virtual User User { get; set; } = null!;
}
