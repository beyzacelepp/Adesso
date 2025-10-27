namespace AdessoWorldLeague.Domain.Entities;

public class GroupTeam : BaseEntity
{
    public int GroupId { get; set; }
    public int TeamId { get; set; }
    public int DrawOrder { get; set; }
    public Group Group { get; set; } = null!;
    public Team Team { get; set; } = null!;
}

