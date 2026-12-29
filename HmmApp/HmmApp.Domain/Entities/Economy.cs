using System;
using System.Collections.Generic;

namespace HmmApp.Domain.Entities;

public partial class Economy
{
    public long Id { get; set; }

    public long? UserId { get; set; }

    public long? HomeId { get; set; }

    public virtual ICollection<EconomicEntry> EconomicEntries { get; set; } = new List<EconomicEntry>();

    public virtual Home? Home { get; set; }

    public virtual User? User { get; set; }
}
