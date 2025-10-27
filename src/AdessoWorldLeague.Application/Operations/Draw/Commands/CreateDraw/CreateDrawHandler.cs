using AdessoWorldLeague.Application.Interfaces;
using AdessoWorldLeague.Domain.Enums;
using AutoMapper;
using MediatR;

namespace AdessoWorldLeague.Application.Operations.Draw.Commands.CreateDraw;

public class CreateDrawHandler : IRequestHandler<CreateDrawRequest, CreateDrawResponse>
{
    private readonly IDrawService _drawService;
    private readonly IRepository<Domain.Entities.Draw> _drawRepository;
    private readonly IMapper _mapper;

    public CreateDrawHandler(
        IDrawService drawService,
        IRepository<Domain.Entities.Draw> drawRepository,
        IMapper mapper)
    {
        _drawService = drawService;
        _drawRepository = drawRepository;
        _mapper = mapper;
    }

    public async Task<CreateDrawResponse> Handle(CreateDrawRequest request, CancellationToken cancellationToken)
    {
        var groupSize = (GroupSize)request.GroupCount;
        
        var draw = await _drawService.CreateDrawAsync(
            request.DrawerFirstName,
            request.DrawerLastName,
            groupSize,
            cancellationToken);
        
        var fullDraw = await _drawRepository.GetByIdAsync(draw.Id, cancellationToken);
        
        return _mapper.Map<CreateDrawResponse>(fullDraw);
    }
}

