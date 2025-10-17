using AutoMapper;
using CPPA.Application.Mappings;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.Consumers;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using Newtonsoft.Json;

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

            CreateMap<CountryListDto, CountryList>()
                .ForMember(dest => dest.name, opt => opt.MapFrom(src => src.name))
                .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.id))
                .ForMember(dest => dest.phonecode, opt => opt.MapFrom(src => src.phonecode)).ReverseMap();

            CreateMap<DataBrokerUser, DataBrokerUserDto>();
            CreateMap<DataBrokerKey, DataBrokerKeyDto>();
            CreateMap<DropRequestExcludedDataBroker, DropRequestExcludedDataBrokerDto>();

            CreateMap<DropRequestExcludedDataBroker, DropRequestExcludedDataBrokerDto>()
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(src => src.DropRequestId));

            CreateMap<DropRequestExcludedDataBrokerDto, DropRequestExcludedDataBroker>()
                .ForMember(dest => dest.DropRequestId, opt => opt.MapFrom(src => src.RequestId));
               

            //Update
            // For updating profile from client
            CreateMap<DataBrokerProfileUpdateDto, DataBroker>()
             .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
             .ForMember(dest => dest.OrganizationName, opt => opt.MapFrom(src => src.OrganizationName))
             .ForMember(dest => dest.BusinessName, opt => opt.MapFrom(src => src.BusinessName))
             .ForMember(dest => dest.PrimaryWebSite, opt => opt.MapFrom(src => src.PrimaryWebSite))
             .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
             .ForMember(dest => dest.PrimaryEmailAddress, opt => opt.MapFrom(src => src.PrimaryEmailAddress))
             .ForMember(dest => dest.PrimaryPhoneNumber, opt => opt.MapFrom(src => src.PrimaryPhoneNumber))
             .ForMember(dest => dest.PrimaryAddressComments, opt => opt.MapFrom(src => src.PrimaryAddressComments))
             .ForMember(dest => dest.PointOfContactFirstName, opt => opt.MapFrom(src => src.PointOfContactFirstName))
             .ForMember(dest => dest.PointOfContactLastName, opt => opt.MapFrom(src => src.PointOfContactLastName))
             .ForMember(dest => dest.PointOfContactMiddleName, opt => opt.MapFrom(src => src.PointOfContactMiddleName))
             .ForMember(dest => dest.PointOfContactEmailAddress, opt => opt.MapFrom(src => src.PointOfContactEmailAddress))
             .ForMember(dest => dest.PointOfContactPhoneNumber, opt => opt.MapFrom(src => src.PointOfContactPhoneNumber))
             .ForMember(dest => dest.FinancialYearId, opt => opt.MapFrom(src => src.FinancialYearId))
                  .ForMember(dest => dest.RegistrationDate, opt => opt.MapFrom(src => src.RegistrationDate))
             .ForMember(dest => dest.StatusCodeId, opt => opt.MapFrom(src => src.StatusCodeId))
             .ForMember(dest => dest.ParentDatabrokerId, opt => opt.MapFrom(src => src.ParentDatabrokerId))
             .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
             .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt)) // Use src.UpdatedAt
             .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
             .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
             .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion))
             .ForMember(dest => dest.DataBrokerKeys, opt => opt.Ignore()) // Ignore navigation property
             .ForMember(dest => dest.FinancialYear, opt => opt.Ignore()) // Ignore navigation property
             .ForMember(dest => dest.StatusCode, opt => opt.Ignore()) // Ignore navigation property
             .ForAllMembers(opts => opts.Condition((src, dest, srcMember, destMember) =>
                 srcMember != null || // Allow non-null values
                 opts.DestinationMember.Name == "BusinessName" || // Allow null for optional fields
                 opts.DestinationMember.Name == "Address" ||
                 opts.DestinationMember.Name == "PrimaryPhoneNumber" ||
                 opts.DestinationMember.Name == "PointOfContactMiddleName" ||
                 opts.DestinationMember.Name == "UpdatedBy"));


            CreateMap<DataBrokerReadDto, DataBroker>()
  .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
  .ForMember(dest => dest.OrganizationName, opt => opt.MapFrom(src => src.OrganizationName))
  .ForMember(dest => dest.BusinessName, opt => opt.MapFrom(src => src.BusinessName))
  .ForMember(dest => dest.PrimaryWebSite, opt => opt.MapFrom(src => src.PrimaryWebSite))
  .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
  .ForMember(dest => dest.PrimaryEmailAddress, opt => opt.MapFrom(src => src.PrimaryEmailAddress))
  .ForMember(dest => dest.PrimaryPhoneNumber, opt => opt.MapFrom(src => src.PrimaryPhoneNumber))
  .ForMember(dest => dest.PrimaryAddressComments, opt => opt.MapFrom(src => src.PrimaryAddressComments))
  .ForMember(dest => dest.PointOfContactFirstName, opt => opt.MapFrom(src => src.PointOfContactFirstName))
  .ForMember(dest => dest.PointOfContactLastName, opt => opt.MapFrom(src => src.PointOfContactLastName))
  .ForMember(dest => dest.PointOfContactMiddleName, opt => opt.MapFrom(src => src.PointOfContactMiddleName))
  .ForMember(dest => dest.PointOfContactEmailAddress, opt => opt.MapFrom(src => src.PointOfContactEmailAddress))
  .ForMember(dest => dest.PointOfContactPhoneNumber, opt => opt.MapFrom(src => src.PointOfContactPhoneNumber))
  .ForMember(dest => dest.FinancialYearId, opt => opt.MapFrom(src => src.FinancialYearId))
  .ForMember(dest => dest.ParentDatabrokerId, opt => opt.MapFrom(src => src.ParentDatabrokerId))
  .ForMember(dest => dest.StatusCodeId, opt => opt.MapFrom(src => src.StatusCodeId))
  .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
  .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt)) // Use src.UpdatedAt
  .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
  .ForMember(dest => dest.RegistrationDate, opt => opt.MapFrom(src => src.RegistrationDate))
  .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
  .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion))
  .ForMember(dest => dest.DataBrokerKeys, opt => opt.Ignore()) // Ignore navigation property
  .ForMember(dest => dest.FinancialYear, opt => opt.Ignore()) // Ignore navigation property
  .ForMember(dest => dest.StatusCode, opt => opt.Ignore()) // Ignore navigation property
  .ForMember(dest => dest.AdditionalInformations, opt => opt.MapFrom(src => src.AdditionalInformations))
  .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.PaymentMethod))
  .ForMember(dest => dest.FNName, opt => opt.MapFrom(src => src.FNName))
 .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.JobTitle))
  .ForMember(dest => dest.SignDate, opt => opt.MapFrom(src => src.SignDate))
  .ForAllMembers(opts => opts.Condition((src, dest, srcMember, destMember) =>
      srcMember != null || // Allow non-null values
      opts.DestinationMember.Name == "BusinessName" || // Allow null for optional fields
      opts.DestinationMember.Name == "Address" ||
      opts.DestinationMember.Name == "PrimaryPhoneNumber" ||
      opts.DestinationMember.Name == "PointOfContactMiddleName" ||
      opts.DestinationMember.Name == "UpdatedBy"));


            CreateMap<DataBroker, DataBrokerReadDto>();
                //.ForMember(dest => dest.FinancialYear, opt => opt.MapFrom(src => src.FinancialYear))
                //.ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.StatusCode))
                ////.ForMember(dest => dest.LookUpType, opt => opt.MapFrom(src => src.LookUpType))
                //.ForMember(dest => dest.DataBrokerUsers, opt => opt.Ignore());
                //.ForMember(dest => dest.DataBrokerKeys, opt => opt.MapFrom(src => src.DataBrokerKeys))
                //.ForMember(dest => dest.AddedBy, opt => opt.MapFrom(src => src.CreatedBy))
                //.ForMember(dest => dest.AddedAt, opt => opt.MapFrom(src => src.CreatedAt));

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

            //Update only status
            CreateMap<DataBrokerStatusUpdateDto, LookUpCode>()
     .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id)) // Map LookUpCode.Id
     .ForMember(dest => dest.CodeName, opt => opt.MapFrom(src => src.NewCodeName)) // Update CodeName
     .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
     .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            //Template Mapper
            CreateMap<CommunicationTemplate, CommunicationTemplateReadDto>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
               .ForMember(dest => dest.TemplateName, opt => opt.MapFrom(src => src.TemplateName))
               .ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.Subject))
               .ForMember(dest => dest.Body, opt => opt.MapFrom(src => src.Body))
               .ForMember(dest => dest.StatusCodeId, opt => opt.MapFrom(src => src.StatusCodeId))
               .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
               .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion));

            CreateMap<DataBrokerCreateDto, DataBroker>()
             .ForMember(dest => dest.Id, opt => opt.Ignore()) // Ignore Id as it will be generated
             .ForMember(dest => dest.OrganizationName, opt => opt.MapFrom(src => src.OrganizationName))
             .ForMember(dest => dest.BusinessName, opt => opt.MapFrom(src => src.BusinessName))
             .ForMember(dest => dest.PrimaryWebSite, opt => opt.MapFrom(src => src.PrimaryWebSite))
             .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
             .ForMember(dest => dest.PrimaryEmailAddress, opt => opt.MapFrom(src => src.PrimaryEmailAddress))
             .ForMember(dest => dest.PrimaryPhoneNumber, opt => opt.MapFrom(src => src.PrimaryPhoneNumber))
             .ForMember(dest => dest.PrimaryAddressComments, opt => opt.MapFrom(src => src.PrimaryAddressComments))
             .ForMember(dest => dest.PointOfContactFirstName, opt => opt.MapFrom(src => src.PointOfContactFirstName))
             .ForMember(dest => dest.PointOfContactLastName, opt => opt.MapFrom(src => src.PointOfContactLastName))
             .ForMember(dest => dest.PointOfContactMiddleName, opt => opt.MapFrom(src => src.PointOfContactMiddleName))
             .ForMember(dest => dest.PointOfContactEmailAddress, opt => opt.MapFrom(src => src.PointOfContactEmailAddress))
             .ForMember(dest => dest.PointOfContactPhoneNumber, opt => opt.MapFrom(src => src.PointOfContactPhoneNumber))

             .ForMember(dest => dest.SecondaryEmailAddress, opt => opt.MapFrom(src => src.SecondaryEmailAddress))
             .ForMember(dest => dest.SecondaryFirstName, opt => opt.MapFrom(src => src.SecondaryFirstName))
             .ForMember(dest => dest.SecondaryLastName, opt => opt.MapFrom(src => src.SecondaryLastName))
             .ForMember(dest => dest.SecondaryPhoneNumber, opt => opt.MapFrom(src => src.SecondaryPhoneNumber))

             .ForMember(dest => dest.BusinessEINorTIN, opt => opt.MapFrom(src => src.BusinessEINorTIN))


             .ForMember(dest => dest.FinancialYearId, opt => opt.MapFrom(src => src.FinancialYearId))
             .ForMember(dest => dest.StatusCodeId, opt => opt.MapFrom(src => src.StatusCodeId))
             .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
             .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
             .ForMember(dest => dest.DataBrokerUsers, opt => opt.Ignore())
             .ForMember(dest => dest.DataBrokerKeys, opt => opt.Ignore())
             .ForMember(dest => dest.DatabrokerPayments, opt => opt.Ignore())
             .ForMember(dest => dest.DataBrokerQuestionAnswers, opt => opt.Ignore())
             .ForMember(dest => dest.DatabrokerAdditionalInformations, opt => opt.Ignore())
             .ForMember(dest => dest.FinancialYear, opt => opt.Ignore())
             .ForMember(dest => dest.StatusCode, opt => opt.Ignore());

            CreateMap<DataDownloadStatusDto, DataDownload>().ReverseMap();

            // Update DataBrokerUserCreateDto to DataBrokerUser mapping
            CreateMap<DataBrokerUserCreateDto, DataBrokerUser>()
               .ForMember(dest => dest.Id, opt => opt.Ignore())
               .ForMember(dest => dest.LoginEmail, opt => opt.MapFrom(src => src.LoginEmail))
               .ForMember(dest => dest.OrganizationEinTin, opt => opt.MapFrom(src => src.OrganizationEinTin))
               .ForMember(dest => dest.DatabrokerId, opt => opt.MapFrom(src => src.DatabrokerId))
               .ForMember(dest => dest.Databroker, opt => opt.MapFrom(src => src.Databroker)) // Map nested DataBrokerCreateDto to DataBroker
               .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
               .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

            //CreateMap<CommunicationTemplateReadDto, CommunicationTemplate>()
            //.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            //.ForMember(dest => dest.TemplateName, opt => opt.MapFrom(src => src.TemplateName))
            //.ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.Subject))
            //.ForMember(dest => dest.Body, opt => opt.MapFrom(src => src.Body))
            //.ForMember(dest => dest.StatusCodeId, opt => opt.MapFrom(src => src.StatusCodeId))
            //.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            //.ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion));
            //
            CreateMap<LookUpCode, LookUpCodeReadDto>();

            CreateMap<DataBroker, DataBrokerDto>()
                .ForMember(dest => dest.AddressFields, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<DataBrokerAddressDto>(src.Address)))
                .ReverseMap();
            CreateMap<DataBrokerUser, DataBrokerUserDto>().ReverseMap();
            CreateMap<DataBrokerCreateDto, DataBroker>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.AddressFields)));
            CreateMap<DataBrokerUserCreateDto, DataBrokerUser>();
            CreateMap<DataBrokerUpdateDto, DataBroker>()
                .ForMember(dest => dest.RegistrationDate,opt => opt.MapFrom(src => src.RegistrationDate))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.AddressFields)))
                .ReverseMap()
                .ForMember(dest => dest.AddressFields, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<DataBrokerAddressDto>(src.Address)));

            CreateMap<DataBrokerQuestion, DataBrokerQuestionDto>()
                //.ForMember(dest => dest.ParentQuestion, opt => opt.MapFrom<LimitedDepthQuestionResolver>())
                //.ForMember(dest => dest.ChildQuestions, opt => opt.MapFrom(src => src.ChildQuestions))
                .ReverseMap();

            CreateMap<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto>().ReverseMap();
            CreateMap<DatabrokerPayment, DatabrokerPaymentDto>().ReverseMap();
            CreateMap<DataBrokerKey, DataBrokerKeyDto>().ReverseMap();
            CreateMap<DataBrokerKey, DataBrokerKeyCreateDto>().ReverseMap();
            CreateMap<DataBrokerKeyPreference, DataBrokerKeyPreferenceDto>().ReverseMap();
            CreateMap<DatabrokerPaymentCreateDto, DatabrokerPayment>();

            CreateMap<DatabrokerAdditionalInformation, DatabrokerAdditionalInformationDto>().ReverseMap();
            CreateMap<DatabrokerAdditionalInformationCreateOrUpdateDto, DatabrokerAdditionalInformation>();

            CreateMap<ConsumerDeviceDeletionStatus, DataDownloadDto>()
                .ForMember(dest => dest.HashedData, opt => opt.MapFrom(src => src.DeviceInfo))
                .ForMember(dest => dest.DataType, opt => opt.MapFrom(src => "MAID"));
            CreateMap<ConsumerEmailDeletionStatus, DataDownloadDto>()
                .ForMember(dest => dest.HashedData, opt => opt.MapFrom(src => src.ConsumerEmail))
                .ForMember(dest => dest.DataType, opt => opt.MapFrom(src => "Email"));
            CreateMap<ConsumerNamesDeletionStatus, DataDownloadDto>()
                .ForMember(dest => dest.HashedData, opt => opt.MapFrom(src => src.ConsumerName))
                .ForMember(dest => dest.DataType, opt => opt.MapFrom(src => "Name"));
            CreateMap<ConsumerPhonesDeletionStatus, DataDownloadDto>()
                .ForMember(dest => dest.HashedData, opt => opt.MapFrom(src => src.ConsumerPhone))
                .ForMember(dest => dest.DataType, opt => opt.MapFrom(src => "Phone"));
            CreateMap<ConsumerZipCodesDeletionStatus, DataDownloadDto>()
                .ForMember(dest => dest.HashedData, opt => opt.MapFrom(src => src.ConsumerZipCode))
                .ForMember(dest => dest.DataType, opt => opt.MapFrom(src => "Zip"));

            CreateMap<DropRequestStatus, DropRequestStatusDto>().ReverseMap();
        }
    }
}
