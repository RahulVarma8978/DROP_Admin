using AutoMapper;
using CPPA.Domain.Entities.Consumer;
using CPPA.SharedKernel.DTOs.Consumers;

namespace CPPA.Application.Consumers.Mappings
{
    public class ConsumerProfile : Profile
    {
        public ConsumerProfile()
        {
            CreateMap<ConsumerCreateDto, Consumer>()
                .ForMember(dest => dest.ConsumerStatusId, opt => opt.MapFrom(src => ConsumerStatusIds.Active));

            CreateMap<ConsumerNameDto, ConsumerName>()
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion));

            CreateMap<ConsumerEmailDto, ConsumerEmail>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion));

            CreateMap<ConsumerPhoneDto, ConsumerPhone>()
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion));

            CreateMap<ConsumerDeviceDto, ConsumerDevice>()
                .ForMember(dest => dest.DeviceInfo, opt => opt.MapFrom(src => src.DeviceIdentifier))
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion));

            CreateMap<ConsumerZipCodeDto, ConsumerZipCode>()
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion));

            CreateMap<ConsumerStatusDto, ConsumerStatus>();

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
