using AdessoWorldLeague.Application.Operations.Draw.Common;

namespace AdessoWorldLeague.Application.Operations.Draw.Commands.CreateDraw;

public class CreateDrawResponse
{
    public int Id { get; set; }
    public string DrawerFirstName { get; set; } = string.Empty;
    public string DrawerLastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int GroupCount { get; set; }
    public List<GroupResponse> Groups { get; set; } = new();
}

