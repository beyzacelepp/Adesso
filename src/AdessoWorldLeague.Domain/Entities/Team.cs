namespace AdessoWorldLeague.Domain.Entities;

public class Team : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
    public ICollection<GroupTeam> GroupTeams { get; set; } = new List<GroupTeam>();
}

