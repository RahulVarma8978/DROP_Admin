using AutoMapper;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.Domain.Entities.Consumer;

namespace CPPA.Application.Mappings
{
    public class DropRequestProfile : Profile
    {
        public DropRequestProfile()
        {
            CreateMap<DropRequestCreateDto, DropRequest>()
                .ForMember(dest => dest.DropRequestStatusId, opt => opt.MapFrom(src => src.DropRequestStatusId))
                .ForMember(dest => dest.ConsumerGuid, opt => opt.MapFrom(src => src.ConsumerGuid))
                .ForMember(dest => dest.SubmittedByAgent, opt => opt.MapFrom(src => src.SubmittedByAgent))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.DropRequestStatuses, opt => opt.Ignore());

            CreateMap<DropRequestUpdateDto, DropRequest>()
                .ForMember(dest => dest.DropRequestStatusId, opt => opt.MapFrom(src => src.DropRequestStatusId))
                .ForMember(dest => dest.ConsumerGuid, opt => opt.MapFrom(src => src.ConsumerGuid))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.DropRequestStatuses, opt => opt.Ignore())
                .ForMember(dest => dest.SubmittedByAgent, opt => opt.Ignore());
                



            CreateMap<DropRequest, DropRequestReadDto>();
            CreateMap<Status, StatusDto>();
            CreateMap<StatusType, StatusTypeDto>();
            CreateMap<DropRequestStatus, DropRequestStatusReadDto>()
                .ForMember(dest => dest.DropRequestId, opt => opt.MapFrom(src => src.DropRequestId))
                .ForMember(dest => dest.DropRequestStatusId, opt => opt.MapFrom(src => src.DropRequestStatusId));

            CreateMap<DropRequestStatus, DropRequestStatusDto>()
                .ForMember(dest => dest.DataBrokerName, opt => opt.MapFrom(src => src.DataBroker.OrganizationName))
                .ForMember(dest => dest.DateUpdated, opt => opt.MapFrom(src => src.UpdatedAt ?? src.CreatedAt));

            // DropRequestExcludedDataBroker mappings with proper field mapping and ignoring auto-generated fields
            CreateMap<DropRequestExcludedDataBrokerDto, DropRequestExcludedDataBroker>()
                .ForMember(dest => dest.DropRequestId, opt => opt.MapFrom(src => src.RequestId));


            CreateMap<DropRequestExcludedDataBroker, DropRequestExcludedDataBrokerDto>()
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(src => src.DropRequestId));

            CreateMap<DropRequestUpdateDto, DropRequest>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}