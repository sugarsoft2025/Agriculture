using AutoMapper;
using Agriculture.Dtos;
using Agriculture.Repositories.Models;

namespace Agriculture.Services.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // CropType mappings
        CreateMap<CropType, CropTypeDto>().ReverseMap();
    }
}
