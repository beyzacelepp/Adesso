namespace AdessoWorldLeague.Application.Operations.Draw.Queries.GetHistory;

public class GetDrawHistoryResponse
{
    public List<DrawHistoryItem> Items { get; set; } = new();
}

public class DrawHistoryItem
{
    public int Id { get; set; }
    public string DrawerFirstName { get; set; } = string.Empty;
    public string DrawerLastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int GroupCount { get; set; }
}

