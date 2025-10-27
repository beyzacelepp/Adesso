namespace AdessoWorldLeague.Domain.Entities;

public class Group : BaseEntity
{
    public string GroupName { get; set; } = string.Empty;
    public int DrawId { get; set; }
    public Draw Draw { get; set; } = null!;
    public ICollection<GroupTeam> GroupTeams { get; set; } = new List<GroupTeam>();
}

