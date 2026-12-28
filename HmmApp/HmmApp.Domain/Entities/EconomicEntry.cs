using HmmApp.Domain.Enums;
using System;
using System.Collections.Generic;

namespace HmmApp.Domain.Entities;

public partial class EconomicEntry
{
    public long Id { get; set; }

    public long EconomyId { get; set; }

    public decimal Value { get; set; }

    public DateOnly Date { get; set; }

    public EconomicEntryType EEType { get; set; }

    public string? Description { get; set; }

    public virtual Economy Economy { get; set; } = null!;

    public virtual EconomyEntryNature EconomyEntryNature { get; set; } = null!;
}
