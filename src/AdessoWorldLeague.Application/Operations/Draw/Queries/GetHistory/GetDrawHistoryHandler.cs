using AdessoWorldLeague.Application.Interfaces;
using AutoMapper;
using MediatR;

namespace AdessoWorldLeague.Application.Operations.Draw.Queries.GetHistory;

public class GetDrawHistoryHandler : IRequestHandler<GetDrawHistoryRequest, GetDrawHistoryResponse>
{
    private readonly IRepository<Domain.Entities.Draw> _drawRepository;
    private readonly IMapper _mapper;

    public GetDrawHistoryHandler(
        IRepository<Domain.Entities.Draw> drawRepository,
        IMapper mapper)
    {
        _drawRepository = drawRepository;
        _mapper = mapper;
    }

    public async Task<GetDrawHistoryResponse> Handle(GetDrawHistoryRequest request, CancellationToken cancellationToken)
    {
        var draws = await _drawRepository.GetAllAsync(cancellationToken);
        var items = _mapper.Map<List<DrawHistoryItem>>(draws);
        
        return new GetDrawHistoryResponse { Items = items };
    }
}

