using AutoMapper;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.DataBrokers;

namespace CPPA.ApplicationMetadata.Mappings
{
    public class CommunicationTemplateProfile : Profile
    {
        public CommunicationTemplateProfile()
        {
            CreateMap<CommunicationTemplate, CommunicationTemplateReadDto>()
                .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.StatusCode))
                .ForMember(dest => dest.AddedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.AddedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion));

            // UpdateDto to Domain
            CreateMap<CommunicationTemplateUpdateDto, CommunicationTemplate>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TemplateName, opt => opt.MapFrom(src => src.TemplateName))
                .ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.Subject))
                .ForMember(dest => dest.Body, opt => opt.MapFrom(src => src.Body))
                .ForMember(dest => dest.StatusCodeId, opt => opt.MapFrom(src => src.StatusCodeId))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion))

                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion))
                .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.StatusCode, opt => opt.Ignore());

            CreateMap<CommunicationTemplateReadDto, CommunicationTemplate>()
      .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
      .ForMember(dest => dest.TemplateName, opt => opt.MapFrom(src => src.TemplateName))
      .ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.Subject))
      .ForMember(dest => dest.Body, opt => opt.MapFrom(src => src.Body))
      .ForMember(dest => dest.StatusCodeId, opt => opt.MapFrom(src => src.StatusCodeId))
      .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
      .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion))
      .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
      .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
      .ForMember(dest => dest.StatusCode, opt => opt.Ignore()) // Ignore navigation property
      
            ;


        }
    }
}