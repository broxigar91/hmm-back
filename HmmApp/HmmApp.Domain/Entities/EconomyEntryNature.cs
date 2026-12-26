using HmmApp.Domain.Enums;

namespace HmmApp.Domain.Entities;

public partial class EconomyEntryNature
{
    public bool IsEssential { get; set; }
    
    public EconomicEntryType EEType { get; set; } //Maybe this is redundant here -> Explore this in the future

    public virtual ICollection<EconomicEntry> EconomicEntries { get; set; } = new List<EconomicEntry>();
}
