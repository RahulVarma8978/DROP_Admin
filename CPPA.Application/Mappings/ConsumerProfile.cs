using AutoMapper;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.DTOs.Consumers;

namespace CPPA.Application.Consumers.Mappings
{
    public class ConsumerProfile : Profile
    {
        public ConsumerProfile()
        {
            // Create Mappings with direct default values
            CreateMap<ConsumerCreateDto, Consumer>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id == Guid.Empty ? Guid.NewGuid() : src.Id))
                .ForMember(dest => dest.ConsumerStatusId, opt => opt.MapFrom(src => ConsumerStatusIds.Active));

            CreateMap<ConsumerIdentityFormDto, ConsumerCreateDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ConsumerGuid == Guid.Empty ? Guid.NewGuid() : src.ConsumerGuid));
           

            CreateMap<ConsumerNameDto, ConsumerName>()
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion));

            CreateMap<ConsumerAgentDto, ConsumerAgent>();


            CreateMap<ConsumerEmailDto, ConsumerEmail>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion));

            CreateMap<ConsumerPhoneDto, ConsumerPhone>()
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion));

            CreateMap<ConsumerDeviceDto, ConsumerDevice>()
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion))
                .ForMember(dest => dest.DeviceInfo, opt => opt.MapFrom(src => src.DeviceIdentifier));

            CreateMap<ConsumerZipCodeDto, ConsumerZipCode>()
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion));
            
            // Read Mappings
            CreateMap<Consumer, ConsumerReadDto>()
                 .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => ParseHashedDateOfBirth(src.DateOfBirth)))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion));

            CreateMap<ConsumerStatusDto, ConsumerStatus>();
            
            CreateMap<ConsumerName, ConsumerNameDto>();
            CreateMap<ConsumerEmail, ConsumerEmailDto>();
            
            CreateMap<ConsumerPhone, ConsumerPhoneDto>();
            CreateMap<ConsumerDevice, ConsumerDeviceDto>()
                .ForMember(dest => dest.DeviceIdentifier, opt => opt.MapFrom(src => src.DeviceInfo));
            CreateMap<ConsumerZipCode, ConsumerZipCodeDto>();
        }

        private DateTime ParseHashedDateOfBirth(string dateOfBirth)
        {
            if (string.IsNullOrEmpty(dateOfBirth))
                return default(DateTime);

            if (IsHashedValue(dateOfBirth))
            {
                return default(DateTime);
            }


            if (DateTime.TryParseExact(dateOfBirth, "MM/dd/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime result))
            {
                return result;
            }
            if (DateTime.TryParseExact(dateOfBirth, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out result))
            {
                return result;
            }
            if (DateTime.TryParse(dateOfBirth, out result))
            {
                return result;
            }


            return default(DateTime);
        }

        private bool IsHashedValue(string value)
        {

            if (value.Length > 20)
            {

                if (value.Contains('=') || value.Contains('+') || value.Contains('/'))
                {
                    return true;
                }

                bool hasDateSeparators = value.Contains('/') || value.Contains('-') || value.Contains(' ');
                if (!hasDateSeparators && value.Length > 15)
                {
                    return true;
                }
            }

            return false;
        }
    }
}

