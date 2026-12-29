using System;
using System.Collections.Generic;

namespace HmmApp.Domain.Entities;

public partial class ShopList
{
    public long Id { get; set; }

    public long ProductId { get; set; }

    public long HomeId { get; set; }

    public int Quantity { get; set; } = 1;

    public bool IsPurchased { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public virtual Home Home { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
