using AutoMapper;
using LogAPI.DTOs;
using LogAPI.Models.Entities;

namespace LogAPI.Mappings;

public sealed class SocietyLogProfile : Profile
{
    public SocietyLogProfile()
    {
        CreateMap<SocietyLogCreateDto, SocietyLog>();
        CreateMap<SocietyLogUpdateDto, SocietyLog>()
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.CreatedDate, options => options.Ignore())
            .ForMember(destination => destination.IsDeleted, options => options.Ignore());
        CreateMap<SocietyLog, SocietyLogResponseDto>();
    }
}
