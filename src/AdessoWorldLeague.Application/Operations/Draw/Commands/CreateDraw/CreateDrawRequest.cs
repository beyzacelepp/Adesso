using MediatR;

namespace AdessoWorldLeague.Application.Operations.Draw.Commands.CreateDraw;

public class CreateDrawRequest : IRequest<CreateDrawResponse>
{
    public string DrawerFirstName { get; set; } = string.Empty;
    public string DrawerLastName { get; set; } = string.Empty;
    public int GroupCount { get; set; }
}

