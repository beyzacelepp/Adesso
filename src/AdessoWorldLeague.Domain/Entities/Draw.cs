using AdessoWorldLeague.Domain.Enums;

namespace AdessoWorldLeague.Domain.Entities;

public class Draw : BaseEntity
{
    public string DrawerFirstName { get; set; } = string.Empty;
    public string DrawerLastName { get; set; } = string.Empty;
    public GroupSize GroupCount { get; set; }
    public ICollection<Group> Groups { get; set; } = new List<Group>();
}

