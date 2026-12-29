using System;
using System.Collections.Generic;

namespace HmmApp.Domain.Entities;

public partial class Home
{
    public long Id { get; set; }

    public string Name { get; set; } = "Mi hogar";

    public virtual Economy? Economy { get; set; }

    public virtual ICollection<HomeTask> HomeTasks { get; set; } = new List<HomeTask>();

    public virtual ICollection<HomeUser> HomeUsers { get; set; } = new List<HomeUser>();

    public virtual ICollection<ShopList> ShopLists { get; set; } = new List<ShopList>();
}
