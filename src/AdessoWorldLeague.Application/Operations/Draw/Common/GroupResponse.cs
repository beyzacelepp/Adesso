namespace AdessoWorldLeague.Application.Operations.Draw.Common;

public class GroupResponse
{
    public string GroupName { get; set; } = string.Empty;
    public List<TeamResponse> Teams { get; set; } = new();
}

