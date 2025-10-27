using AdessoWorldLeague.Application.Operations.Draw.Commands.CreateDraw;
using AdessoWorldLeague.Application.Operations.Draw.Common;
using AdessoWorldLeague.Application.Operations.Draw.Queries.GetById;
using AdessoWorldLeague.Application.Operations.Draw.Queries.GetHistory;
using AdessoWorldLeague.Domain.Entities;
using AutoMapper;

namespace AdessoWorldLeague.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Domain.Entities.Draw, CreateDrawResponse>()
            .ForMember(dest => dest.GroupCount, opt => opt.MapFrom(src => (int)src.GroupCount));

        CreateMap<Domain.Entities.Draw, GetDrawByIdResponse>()
            .ForMember(dest => dest.GroupCount, opt => opt.MapFrom(src => (int)src.GroupCount));

        CreateMap<Domain.Entities.Draw, DrawHistoryItem>()
            .ForMember(dest => dest.GroupCount, opt => opt.MapFrom(src => (int)src.GroupCount));

        CreateMap<Group, GroupResponse>()
            .ForMember(dest => dest.Teams, opt => opt.MapFrom(src => src.GroupTeams.Select(gt => gt.Team)));

        CreateMap<Team, TeamResponse>()
            .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.Country.Name));
    }
}

