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
           
            CreateMap<ConsumerCreateDto, Consumer>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id == Guid.Empty ? Guid.NewGuid() : src.Id))
                .ForMember(dest => dest.ConsumerStatusId, opt => opt.MapFrom(src => ConsumerStatusIds.Active));

            CreateMap<ConsumerIdentityFormDto, ConsumerCreateDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ConsumerGuid == Guid.Empty ? Guid.NewGuid() : src.ConsumerGuid));

            CreateMap<ComplaintDto, Complaint>()
                .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => ComplaintStatusIds.PendingApproval));


            CreateMap<ConsumerNameDto, ConsumerName>()
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion));
            CreateMap<DropRequestCreateDto, DropRequest>()
                .ForMember(dest => dest.DropRequestStatusId, opt => opt.MapFrom(src => DropRequestStatusIds.PostedByConsumer));

            CreateMap<ConsumerAgentDto, ConsumerAgent>();
            CreateMap<ConsumerActivityLogDto, ConsumerActivityLog>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));
            CreateMap<ConsumerNotesDto, ConsumerNotes>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));

            CreateMap<CountryListDto, CountryList>()
                .ForMember(dest => dest.name, opt => opt.MapFrom(src => src.name))
                .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.id))
                .ForMember(dest => dest.phonecode, opt => opt.MapFrom(src => src.phonecode)).ReverseMap(); 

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
            CreateMap<ConsumerMAIDDto, ConsumerMAID>()
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion));
            CreateMap<ConsumerTVIDDto, ConsumerTVID>()
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion));
            CreateMap<ConsumerVINDto, ConsumerVIN>()
                .ForMember(dest => dest.DeletionStatusId, opt => opt.MapFrom(src => DeletionStatusIds.ReadyForDeletion));
            CreateMap<SubscriptionemailDTO, Subscriptionemail>();
            CreateMap<ConsumerActivityLog, ConsumerActivityLogDto>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));
            // Read Mappings
            CreateMap<Consumer, ConsumerReadDto>()
                 .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src =>src.DateOfBirth))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion));

            CreateMap<Complaint, ComplaintDto>();

            CreateMap<ConsumerStatusDto, ConsumerStatus>();
            CreateMap<ConsumerAgent, ConsumerAgentDto>();

            CreateMap<ConsumerName, ConsumerNameDto>();
            CreateMap<ConsumerEmail, ConsumerEmailDto>();
            
            CreateMap<ConsumerPhone, ConsumerPhoneDto>();
            CreateMap<ConsumerDevice, ConsumerDeviceDto>()
                .ForMember(dest => dest.DeviceIdentifier, opt => opt.MapFrom(src => src.DeviceInfo));
            CreateMap<ConsumerZipCode, ConsumerZipCodeDto>();
            CreateMap<ConsumerMAID, ConsumerMAIDDto>();
            CreateMap<ConsumerTVID, ConsumerTVIDDto>();
            CreateMap<ConsumerVIN, ConsumerVINDto>();
            CreateMap<ConsumerNotes, ConsumerNotesDto>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));

            CreateMap<ConsumerReadDto,ConsumerIdentityFormDto>()
                .ForMember(dest => dest.ConsumerGuid, opt => opt.MapFrom(src => src.Id == Guid.Empty ? Guid.NewGuid() : src.Id));

        }

        
    }
}

