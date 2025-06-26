using AutoMapper;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.CppaUsers;

namespace CPPA.ApplicationMetadata.Mappings
{
    public class CppaUserProfile : Profile
    {
        public CppaUserProfile()
        {
            CreateMap<CppaUserCreateDto, CppaUser>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.RoleName))
            .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url))
            .ForMember(dest => dest.StatusCodeId, opt => opt.MapFrom(src => src.StatusCodeId))
            .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion))
            .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
            .ForMember(dest => dest.StatusCode, opt => opt.Ignore());



            CreateMap<CppaUser, CppaUserReadDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.RoleName))
            .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url))
            .ForMember(dest => dest.StatusCodeId, opt => opt.MapFrom(src => src.StatusCodeId));
            

            //CreateMap<CppaUserReadDto,CppaUser>()
            //   .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            //.ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            //.ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
            //.ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.RoleName))
            //.ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url))
        }
    }
}
