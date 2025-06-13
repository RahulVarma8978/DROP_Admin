using AutoMapper;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.DataBrokers;

namespace CPPA.ApplicationMetadata.Mappings
{
    public class DataBrokerProfile : Profile
    {
        public DataBrokerProfile()
        {
            CreateMap<FinancialYear, FinancialYearDto>();
            CreateMap<LookUpCode, LookUpCodeDto>();
            CreateMap<LookUpCode, LookUpCodeDto>()
      .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.CodeName)) 
      .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));
          
            CreateMap<DropRequestExcludedDataBroker, DropRequestExcludedDataBrokerDto>();
          

            CreateMap<DataBroker, DataBrokerReadDto>()
                .ForMember(dest => dest.FinancialYear, opt => opt.MapFrom(src => src.FinancialYear))
                .ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.StatusCode))
                //.ForMember(dest => dest.LookUpType, opt => opt.MapFrom(src => src.LookUpType))
                .ForMember(dest => dest.DataBrokerUsers, opt => opt.MapFrom(src => src.DataBrokerUsers))
                .ForMember(dest => dest.DataBrokerKeys, opt => opt.MapFrom(src => src.DataBrokerKeys))
                .ForMember(dest => dest.AddedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.AddedAt, opt => opt.MapFrom(src => src.CreatedAt));

            // Add this mapping if you want to keep using AutoMapper
            CreateMap<DataBroker, DataBrokerSnapshotDto>()
                .ForMember(dest => dest.AccountStatus, opt => opt.MapFrom(src => src.StatusCode.Description))
                .ForMember(dest => dest.RegistrationStatus, opt => opt.MapFrom(src => src.StatusCode.Description))               
                .AfterMap((src, dest) =>
                {
                    dest.DownloadDate = src.UpdatedAt;
                    dest.UploadDate = src.UpdatedAt;
                    dest.LastActive = src.UpdatedAt;
                });
				
				
			CreateMap<DataBrokerDto, DataBroker>().ReverseMap();
            CreateMap<DataBrokerUserDto, DataBrokerUser>().ReverseMap();
            CreateMap<DataBrokerKeyDto, DataBrokerKey>().ReverseMap();
            CreateMap<DataBrokerQuestionDto, DataBrokerQuestion>().ReverseMap();
            CreateMap<DataBrokerQuestionAnswerDto, DataBrokerQuestionAnswer>().ReverseMap();
            CreateMap<PaymentDto, Payment>().ReverseMap();
            CreateMap<FinancialYearDto, FinancialYear>().ReverseMap();
        }
    }
}