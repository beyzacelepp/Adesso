using MediatR;

namespace AdessoWorldLeague.Application.Operations.Draw.Queries.GetById;

public class GetDrawByIdRequest : IRequest<GetDrawByIdResponse>
{
    public int DrawId { get; set; }
}

