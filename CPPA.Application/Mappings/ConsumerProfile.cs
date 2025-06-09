using AutoMapper;
using CPPA.Domain.Entities.Consumer;
using CPPA.SharedKernel.DTOs.Consumers;

namespace CPPA.Application.Consumers.Mappings
{
    public class ConsumerProfile : Profile
    {
        public ConsumerProfile()
        {
            // Create Mappings
            CreateMap<ConsumerCreateDto, Consumer>();
            CreateMap<ConsumerNameDto, ConsumerName>();
            CreateMap<ConsumerEmailDto, ConsumerEmail>();
            CreateMap<ConsumerEmailDto, ConsumerEmail>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));

            CreateMap<ConsumerPhoneDto, ConsumerPhone>();
            CreateMap<ConsumerDeviceDto, ConsumerDevice>();
            CreateMap<ConsumerZipCodeDto, ConsumerZipCode>();

            // Read Mappings
            CreateMap<Consumer, ConsumerReadDto>()
                    .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                    .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                    .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
                    .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                    .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion));

            CreateMap<ConsumerName, ConsumerNameDto>();
            CreateMap<ConsumerEmail, ConsumerEmailDto>();
            CreateMap<ConsumerPhone, ConsumerPhoneDto>();
            CreateMap<ConsumerDevice, ConsumerDeviceDto>();
            CreateMap<ConsumerZipCode, ConsumerZipCodeDto>();
        }
    }
}
