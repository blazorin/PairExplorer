using AutoMapper;
using Model.Data;
using Shared.Dto;


namespace Model.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Main map
        CreateMap<Pair, PairDto>();
    }
    
}