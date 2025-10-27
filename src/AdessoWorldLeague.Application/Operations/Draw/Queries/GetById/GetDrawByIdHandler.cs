using AdessoWorldLeague.Application.Interfaces;
using AdessoWorldLeague.Domain.Exceptions;
using AutoMapper;
using MediatR;

namespace AdessoWorldLeague.Application.Operations.Draw.Queries.GetById;

public class GetDrawByIdHandler : IRequestHandler<GetDrawByIdRequest, GetDrawByIdResponse>
{
    private readonly IRepository<Domain.Entities.Draw> _drawRepository;
    private readonly IMapper _mapper;

    public GetDrawByIdHandler(
        IRepository<Domain.Entities.Draw> drawRepository,
        IMapper mapper)
    {
        _drawRepository = drawRepository;
        _mapper = mapper;
    }

    public async Task<GetDrawByIdResponse> Handle(GetDrawByIdRequest request, CancellationToken cancellationToken)
    {
        var draw = await _drawRepository.GetByIdAsync(request.DrawId, cancellationToken);
        
        if (draw == null)
        {
            throw new DomainException(request.DrawId.ToString() + " not found.");
        }

        return _mapper.Map<GetDrawByIdResponse>(draw);
    }
}

