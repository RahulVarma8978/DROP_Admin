using CPPA.Application.Common.Behaviors;
using CPPA.Application.Common.CQRS;
using CPPA.Application.Common.CQRS.Consumer;
using CPPA.Application.Common.CQRS.DataBroker;
using CPPA.Application.Validators.Consumers;
using CPPA.Application.Validators.DataBrokers;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.Consumers;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Results;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Reflection;

namespace CPPA.Application.DependencyInjection
{
    public static class ApplicationServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            services.AddScoped<IRequestHandler<CreateEntityCommand<Consumer, ConsumerCreateDto, Guid>, Guid>, CreateEntityCommandHandler<Consumer, ConsumerCreateDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<DataBroker, DataBrokerCreateDto, Guid>, Guid>, CreateEntityCommandHandler<DataBroker, DataBrokerCreateDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<DataBrokerUser, DataBrokerUserCreateDto, Guid>, Guid>, CreateEntityCommandHandler<DataBrokerUser, DataBrokerUserCreateDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto, Guid>, Guid>, CreateEntityCommandHandler<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<DataBrokerKey, DataBrokerKeyCreateDto, Guid>, Guid>, CreateEntityCommandHandler<DataBrokerKey, DataBrokerKeyCreateDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<DataBrokerKeyPreference, DataBrokerKeyPreferenceDto, Guid>, Guid>, CreateEntityCommandHandler<DataBrokerKeyPreference, DataBrokerKeyPreferenceDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<DataDownload, DataDownloadStatusDto, Guid>, Guid>, CreateEntityCommandHandler<DataDownload, DataDownloadStatusDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<DatabrokerPayment, DatabrokerPaymentCreateDto, Guid>, Guid>, CreateEntityCommandHandler<DatabrokerPayment, DatabrokerPaymentCreateDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<DropRequestExcludedDataBroker, DropRequestExcludedDataBrokerDto, Guid>, Guid>, CreateEntityCommandHandler<DropRequestExcludedDataBroker, DropRequestExcludedDataBrokerDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<DropRequest, DropRequestCreateDto, Guid>, Guid>, CreateEntityCommandHandler<DropRequest, DropRequestCreateDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<ConsumerName, ConsumerNameDto, Guid>, Guid>, CreateEntityCommandHandler<ConsumerName, ConsumerNameDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<ConsumerEmail, ConsumerEmailDto, Guid>, Guid>, CreateEntityCommandHandler<ConsumerEmail, ConsumerEmailDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<ConsumerPhone, ConsumerPhoneDto, Guid>, Guid>, CreateEntityCommandHandler<ConsumerPhone, ConsumerPhoneDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<ConsumerZipCode, ConsumerZipCodeDto, Guid>, Guid>, CreateEntityCommandHandler<ConsumerZipCode, ConsumerZipCodeDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<ConsumerMAID, ConsumerMAIDDto, Guid>, Guid>, CreateEntityCommandHandler<ConsumerMAID, ConsumerMAIDDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<ConsumerTVID, ConsumerTVIDDto, Guid>, Guid>, CreateEntityCommandHandler<ConsumerTVID, ConsumerTVIDDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<ConsumerVIN, ConsumerVINDto, Guid>, Guid>, CreateEntityCommandHandler<ConsumerVIN, ConsumerVINDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<ConsumerDevice, ConsumerDeviceDto, Guid>, Guid>, CreateEntityCommandHandler<ConsumerDevice, ConsumerDeviceDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<ConsumerAgent, ConsumerAgentDto, Guid>, Guid>, CreateEntityCommandHandler<ConsumerAgent, ConsumerAgentDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<Complaint, ComplaintDto, Guid>, Guid>, CreateEntityCommandHandler<Complaint, ComplaintDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<DatabrokerAdditionalInformation, DatabrokerAdditionalInformationCreateOrUpdateDto, Guid>, Guid>, CreateEntityCommandHandler<DatabrokerAdditionalInformation, DatabrokerAdditionalInformationCreateOrUpdateDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<ConsumerActivityLog, ConsumerActivityLogDto, Guid>, Guid>, CreateEntityCommandHandler<ConsumerActivityLog, ConsumerActivityLogDto, Guid>>();
            services.AddScoped<IRequestHandler<CreateEntityCommand<ConsumerNotes, ConsumerNotesDto, Guid>, Guid>, CreateEntityCommandHandler<ConsumerNotes, ConsumerNotesDto, Guid>>();

            services.AddScoped<IRequestHandler<SaveSubscriptionEmailCommand, int>, SaveSubscriptionEmailCommandHandler>();


            services.AddScoped<IRequestHandler<UpdateConsumerAgentCommand, ConsumerAgentDto?>, UpdateConsumerAgentCommandHandler>();
            services.AddScoped<IRequestHandler<UpdateComplaintStatusCommand, bool>, UpdateComplaintStatusCommandHandler>();
            services.AddScoped<IRequestHandler<UpdateDropRequestFeedbackCommand, bool>, UpdateDropRequestFeedbackCommandHandler>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<DataBroker, DataBrokerReadDto>, Unit>, UpdateEntityCommandHandler<DataBroker, DataBrokerReadDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<DataBrokerKey, DataBrokerKeyDto>, Unit>, UpdateEntityCommandHandler<DataBrokerKey, DataBrokerKeyDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<DataBroker, DataBrokerUpdateDto>, Unit>, UpdateEntityCommandHandler<DataBroker, DataBrokerUpdateDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto>, Unit>, UpdateEntityCommandHandler<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<DropRequest, DropRequestUpdateDto>, Unit>, UpdateEntityCommandHandler<DropRequest, DropRequestUpdateDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<Consumer, ConsumerReadDto>, Unit>, UpdateEntityCommandHandler<Consumer, ConsumerReadDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<ConsumerName, ConsumerNameDto>, Unit>, UpdateEntityCommandHandler<ConsumerName, ConsumerNameDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<ConsumerEmail, ConsumerEmailDto>, Unit>, UpdateEntityCommandHandler<ConsumerEmail, ConsumerEmailDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<ConsumerPhone, ConsumerPhoneDto>, Unit>, UpdateEntityCommandHandler<ConsumerPhone, ConsumerPhoneDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<ConsumerZipCode, ConsumerZipCodeDto>, Unit>, UpdateEntityCommandHandler<ConsumerZipCode, ConsumerZipCodeDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<ConsumerDevice, ConsumerDeviceDto>, Unit>, UpdateEntityCommandHandler<ConsumerDevice, ConsumerDeviceDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<ConsumerMAID, ConsumerMAIDDto>, Unit>, UpdateEntityCommandHandler<ConsumerMAID, ConsumerMAIDDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<ConsumerTVID, ConsumerTVIDDto>, Unit>, UpdateEntityCommandHandler<ConsumerTVID, ConsumerTVIDDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<ConsumerVIN, ConsumerVINDto>, Unit>, UpdateEntityCommandHandler<ConsumerVIN, ConsumerVINDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<ConsumerAgent, ConsumerAgentDto>, Unit>, UpdateEntityCommandHandler<ConsumerAgent, ConsumerAgentDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<DataDownload, DataDownloadStatusDto>, Unit>, UpdateEntityCommandHandler<DataDownload, DataDownloadStatusDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommandTracking<DataDownload, DataDownloadStatusDto>, Unit>, UpdateEntityCommandTrackingHandler<DataDownload, DataDownloadStatusDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommandTracking<DropRequest, DropRequestUpdateDto>, Unit>, UpdateEntityCommandTrackingHandler<DropRequest, DropRequestUpdateDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<DatabrokerAdditionalInformation, DatabrokerAdditionalInformationCreateOrUpdateDto>, Unit>, UpdateEntityCommandHandler<DatabrokerAdditionalInformation, DatabrokerAdditionalInformationCreateOrUpdateDto>>();
            services.AddScoped<IRequestHandler<UpdateEntityCommand<DatabrokerAdditionalInformation, DatabrokerAdditionalInformation>, Unit>, UpdateEntityCommandHandler<DatabrokerAdditionalInformation, DatabrokerAdditionalInformation>>();


            services.AddScoped<IRequestHandler<GenericQueryList<DataBrokerUser, DataBrokerUserDto>, DataBrokerUserDto>, GenericQueryListHandler<DataBrokerUser, DataBrokerUserDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<DataBroker, DataBrokerDto>, DataBrokerDto>, GenericQueryListHandler<DataBroker, DataBrokerDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<DropRequest, DropRequestReadDto>, DropRequestReadDto>, GenericQueryListHandler<DropRequest, DropRequestReadDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<FinancialYear, FinancialYearDto>, FinancialYearDto>, GenericQueryListHandler<FinancialYear, FinancialYearDto>>();
            services.AddScoped<IRequestHandler<GenericQuery<DataBrokerUser, DataBrokerUserDto>, DataBrokerUserDto>, GenericQueryHandler<DataBrokerUser, DataBrokerUserDto>>();
            services.AddScoped<IRequestHandler<GenericQuery<FinancialYear, FinancialYearDto>, FinancialYearDto>, GenericQueryHandler<FinancialYear, FinancialYearDto>>();
            services.AddScoped<IRequestHandler<GenericQuery<Complaint, ComplaintDto>, ComplaintDto>, GenericQueryHandler<Complaint, ComplaintDto>>();


            services.AddScoped<IRequestHandler<GenericQueryList<DropRequestExcludedDataBroker, DropRequestExcludedDataBrokerDto>, DropRequestExcludedDataBrokerDto>, GenericQueryListHandler<DropRequestExcludedDataBroker, DropRequestExcludedDataBrokerDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<DataDownload, DataDownloadStatusDto>, DataDownloadStatusDto>, GenericQueryListHandler<DataDownload, DataDownloadStatusDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<ConsumerName, ConsumerNameDto>, ConsumerNameDto>, GenericQueryListHandler<ConsumerName, ConsumerNameDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<ConsumerEmail, ConsumerEmailDto>, ConsumerEmailDto>, GenericQueryListHandler<ConsumerEmail, ConsumerEmailDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<ConsumerPhone, ConsumerPhoneDto>, ConsumerPhoneDto>, GenericQueryListHandler<ConsumerPhone, ConsumerPhoneDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<ConsumerZipCode, ConsumerZipCodeDto>, ConsumerZipCodeDto>, GenericQueryListHandler<ConsumerZipCode, ConsumerZipCodeDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<ConsumerDevice, ConsumerDeviceDto>, ConsumerDeviceDto>, GenericQueryListHandler<ConsumerDevice, ConsumerDeviceDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<ConsumerMAID, ConsumerMAIDDto>, ConsumerMAIDDto>, GenericQueryListHandler<ConsumerMAID, ConsumerMAIDDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<ConsumerTVID, ConsumerTVIDDto>, ConsumerTVIDDto>, GenericQueryListHandler<ConsumerTVID, ConsumerTVIDDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<ConsumerVIN, ConsumerVINDto>, ConsumerVINDto>, GenericQueryListHandler<ConsumerVIN, ConsumerVINDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<ConsumerAgent, ConsumerAgentDto>, ConsumerAgentDto>, GenericQueryListHandler<ConsumerAgent, ConsumerAgentDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<Complaint, ComplaintDto>, ComplaintDto>, GenericQueryListHandler<Complaint, ComplaintDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<Consumer, ConsumerReadDto>, ConsumerReadDto>, GenericQueryListHandler<Consumer, ConsumerReadDto>>();
            services.AddScoped<IRequestHandler<GenericQueryList<CountryList, CountryListDto>, CountryListDto>, GenericQueryListHandler<CountryList, CountryListDto>>();

            services.AddScoped<IRequestHandler<GetEntityByIdQuery<Consumer, ConsumerReadDto>, ConsumerReadDto>, GetEntityByIdQueryHandler<Consumer, ConsumerReadDto>>();
            services.AddScoped<IRequestHandler<GetEntityByIdQuery<DataBroker, DataBrokerDto>, DataBrokerDto>, GetEntityByIdQueryHandler<DataBroker, DataBrokerDto>>();
            services.AddScoped<IRequestHandler<GetEntityByIdQuery<DataBroker, DataBrokerReadDto>, DataBrokerReadDto>, GetEntityByIdQueryHandler<DataBroker, DataBrokerReadDto>>();
            services.AddScoped<IRequestHandler<GetEntityByIdQuery<DataBroker, DataBrokerUpdateDto>, DataBrokerUpdateDto>, GetEntityByIdQueryHandler<DataBroker, DataBrokerUpdateDto>>();
            services.AddScoped<IRequestHandler<GetEntityByIdQuery<DataBrokerKey, DataBrokerKeyDto>, DataBrokerKeyDto>, GetEntityByIdQueryHandler<DataBrokerKey, DataBrokerKeyDto>>();
            services.AddScoped<IRequestHandler<GetEntityByIdQuery<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto>, DataBrokerQuestionAnswerDto>, GetEntityByIdQueryHandler<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto>>();
            services.AddScoped<IRequestHandler<GetEntityByIdQuery<Complaint, ComplaintDto>, ComplaintDto>, GetEntityByIdQueryHandler<Complaint, ComplaintDto>>();
            services.AddScoped<IRequestHandler<GetEntityByIdQuery<DropRequest, DropRequestReadDto>, DropRequestReadDto>, GetEntityByIdQueryHandler<DropRequest, DropRequestReadDto>>();
            services.AddScoped<IRequestHandler<GetEntityByIdQuery<DropRequest, DropRequestUpdateDto>, DropRequestUpdateDto>, GetEntityByIdQueryHandler<DropRequest, DropRequestUpdateDto>>();
            services.AddScoped<IRequestHandler<GetEntityByIdQuery<DatabrokerPayment, DatabrokerPaymentDto>, DatabrokerPaymentDto>, GetEntityByIdQueryHandler<DatabrokerPayment, DatabrokerPaymentDto>>();
            services.AddScoped<IRequestHandler<GetEntityByIdQuery<DatabrokerAdditionalInformation, DatabrokerAdditionalInformation>, DatabrokerAdditionalInformation>, GetEntityByIdQueryHandler<DatabrokerAdditionalInformation, DatabrokerAdditionalInformation>>();



            services.AddScoped<IRequestHandler<ListEntitiesQuery<Consumer, ConsumerReadDto>, PaginatedResult<ConsumerReadDto>>, ListEntitiesQueryHandler<Consumer, ConsumerReadDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<DataBrokerQuestion, DataBrokerQuestionDto>, PaginatedResult<DataBrokerQuestionDto>>, ListEntitiesQueryHandler<DataBrokerQuestion, DataBrokerQuestionDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto>, PaginatedResult<DataBrokerQuestionAnswerDto>>, ListEntitiesQueryHandler<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<LookUpCode, LookUpCodeDto>, PaginatedResult<LookUpCodeDto>>, ListEntitiesQueryHandler<LookUpCode, LookUpCodeDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<CountryList, CountryListDto>, PaginatedResult<CountryListDto>>, ListEntitiesQueryHandler<CountryList, CountryListDto>>();

            services.AddScoped<IRequestHandler<GenericQueryList<LookUpCode, LookUpCodeDto>, LookUpCodeDto>, GenericQueryListHandler<LookUpCode, LookUpCodeDto>>();


            services.AddScoped<IRequestHandler<ListEntitiesQuery<ConsumerDeviceDeletionStatus, DataDownloadDto>, PaginatedResult<DataDownloadDto>>, ListEntitiesQueryHandler<ConsumerDeviceDeletionStatus, DataDownloadDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<ConsumerEmailDeletionStatus, DataDownloadDto>, PaginatedResult<DataDownloadDto>>, ListEntitiesQueryHandler<ConsumerEmailDeletionStatus, DataDownloadDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<ConsumerNamesDeletionStatus, DataDownloadDto>, PaginatedResult<DataDownloadDto>>, ListEntitiesQueryHandler<ConsumerNamesDeletionStatus, DataDownloadDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<ConsumerPhonesDeletionStatus, DataDownloadDto>, PaginatedResult<DataDownloadDto>>, ListEntitiesQueryHandler<ConsumerPhonesDeletionStatus, DataDownloadDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<ConsumerZipCodesDeletionStatus, DataDownloadDto>, PaginatedResult<DataDownloadDto>>, ListEntitiesQueryHandler<ConsumerZipCodesDeletionStatus, DataDownloadDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<DropRequestStatus, DropRequestStatusDto>, PaginatedResult<DropRequestStatusDto>>, ListEntitiesQueryHandler<DropRequestStatus, DropRequestStatusDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<DropRequest, DropRequestReadDto>, PaginatedResult<DropRequestReadDto>>, ListEntitiesQueryHandler<DropRequest, DropRequestReadDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<DatabrokerPayment, DatabrokerPaymentDto>, PaginatedResult<DatabrokerPaymentDto>>, ListEntitiesQueryHandler<DatabrokerPayment, DatabrokerPaymentDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<DatabrokerAdditionalInformation, DatabrokerAdditionalInformationDto>, PaginatedResult<DatabrokerAdditionalInformationDto>>, ListEntitiesQueryHandler<DatabrokerAdditionalInformation, DatabrokerAdditionalInformationDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<ConsumerActivityLog, ConsumerActivityLogDto>, PaginatedResult<ConsumerActivityLogDto>>, ListEntitiesQueryHandler<ConsumerActivityLog, ConsumerActivityLogDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesQuery<ConsumerNotes, ConsumerNotesDto>, PaginatedResult<ConsumerNotesDto>>, ListEntitiesQueryHandler<ConsumerNotes, ConsumerNotesDto>>();

            services.AddScoped<
                IRequestHandler<ListDeletionDataQuery<ConsumerDeviceDeletionStatus>, PaginatedResult<DataDownloadDto>>,
                ListDeletionDataQueryHandler<ConsumerDeviceDeletionStatus>>();
            services.AddScoped<
                IRequestHandler<ListDeletionDataQuery<ConsumerEmailDeletionStatus>, PaginatedResult<DataDownloadDto>>,
                ListDeletionDataQueryHandler<ConsumerEmailDeletionStatus>>();
            services.AddScoped<
                IRequestHandler<ListDeletionDataQuery<ConsumerNamesDeletionStatus>, PaginatedResult<DataDownloadDto>>,
                ListDeletionDataQueryHandler<ConsumerNamesDeletionStatus>>();
            services.AddScoped<
                IRequestHandler<ListDeletionDataQuery<ConsumerPhonesDeletionStatus>, PaginatedResult<DataDownloadDto>>,
                ListDeletionDataQueryHandler<ConsumerPhonesDeletionStatus>>();
            services.AddScoped<
                IRequestHandler<ListDeletionDataQuery<ConsumerZipCodesDeletionStatus>, PaginatedResult<DataDownloadDto>>,
                ListDeletionDataQueryHandler<ConsumerZipCodesDeletionStatus>>();

            services.AddScoped<IRequestHandler<CPPA.Application.Common.CQRS.Consumer.GetAllDataBrokersQuery, List<CPPA.SharedKernel.DTOs.Consumers.GetAllDataBrokersDto>>, CPPA.Application.Common.CQRS.Consumer.GetAllDataBrokersQueryHandler>();
            services.AddScoped<IRequestHandler<CPPA.Application.Common.CQRS.Consumer.GetDropRequestSummaryQuery, CPPA.SharedKernel.DTOs.Consumers.DropRequestSummaryDto>, CPPA.Application.Common.CQRS.Consumer.GetDropRequestSummaryQueryHandler>();
            services.AddScoped<IRequestHandler<GetDataBrokerDeletionStatusCountQuery, DataBrokerDeletionStatusCountDto>, GetDataBrokerDeletionStatusCountQueryHandler>();
            services.AddScoped<IRequestHandler<GetAllDataBrokerCountQuery, DataBrokerTotalCountDto>, GetAllDataBrokerCountQueryHandler>();

            services.AddScoped<IRequestHandler<DeleteEntityCommand<DataBrokerKeyPreference>, Unit>, DeleteEntityCommandHandler<DataBrokerKeyPreference>>();
            services.AddScoped<IRequestHandler<DeleteEntityCommand<DropRequestExcludedDataBroker>, Unit>, DeleteEntityCommandHandler<DropRequestExcludedDataBroker>>();
            services.AddScoped<IRequestHandler<DeleteEntityCommand<ConsumerName>, Unit>, DeleteEntityCommandHandler<ConsumerName>>();
            services.AddScoped<IRequestHandler<DeleteEntityCommand<ConsumerEmail>, Unit>, DeleteEntityCommandHandler<ConsumerEmail>>();
            services.AddScoped<IRequestHandler<DeleteEntityCommand<ConsumerPhone>, Unit>, DeleteEntityCommandHandler<ConsumerPhone>>();
            services.AddScoped<IRequestHandler<DeleteEntityCommand<ConsumerZipCode>, Unit>, DeleteEntityCommandHandler<ConsumerZipCode>>();
            services.AddScoped<IRequestHandler<DeleteEntityCommand<ConsumerDevice>, Unit>, DeleteEntityCommandHandler<ConsumerDevice>>();
            services.AddScoped<IRequestHandler<DeleteEntityCommand<ConsumerAgent>, Unit>, DeleteEntityCommandHandler<ConsumerAgent>>();
            services.AddScoped<IRequestHandler<DeleteEntityCommand<DataBrokerKeyPreference>, Unit>, DeleteEntityCommandHandler<DataBrokerKeyPreference>>();
           
            services.AddScoped<IRequestHandler<ListEntitiesQuery<CommunicationTemplate, CommunicationTemplateReadDto>, PaginatedResult<CommunicationTemplateReadDto>>, ListEntitiesQueryHandler<CommunicationTemplate, CommunicationTemplateReadDto>>();
            services.AddScoped<IRequestHandler<ListEntitiesNoTrackingQuery<DataBrokerKeyPreference, DataBrokerKeyPreferenceDto>, PaginatedResult<DataBrokerKeyPreferenceDto>>, ListEntitiesNoTrackingQueryHandler<DataBrokerKeyPreference, DataBrokerKeyPreferenceDto>>();
            services.AddScoped<IRequestHandler<GetEntityByIdQuery<CommunicationTemplate, CommunicationTemplateReadDto>, CommunicationTemplateReadDto>, GetEntityByIdQueryHandler<CommunicationTemplate, CommunicationTemplateReadDto>>();

            services.AddScoped<IRequestHandler<DownloadNextDataExportCommand, DataExportDto>, DownloadNextDataExportCommandHandler>();

            // Register all validators in the same assembly as your DTO validators
            services.AddValidatorsFromAssemblyContaining<ConsumerCreateDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<ConsumerEmailDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<ConsumerPhoneDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<ConsumerDeviceDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<ConsumerNameDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<ConsumerZipCodeDtoValidator>();

            services.AddValidatorsFromAssemblyContaining<DataBrokerQuestionAnswerDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<DataBrokerDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<DataBrokerKeyDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<DataBrokerQuestionDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<DataBrokerUserDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<PaymentDtoValidator>();

            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(HashingBehavior<,>));

            return services;
        }
    }

}