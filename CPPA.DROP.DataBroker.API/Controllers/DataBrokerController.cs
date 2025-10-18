using CPPA.Application.Common.CQRS;
using CPPA.Application.Common.CQRS.DataBroker;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Infrastructure.Messaging;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Filtering;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;
using System.Threading;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace CPPA.DROP.DataBroker.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DataBrokerController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<DataBrokerController> _logger;
        private readonly IMessageBusService _messageBusService;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
        private readonly string _actor;
        private readonly IConfiguration _configuration;
        private INotificationService _notificationService;
            
        public DataBrokerController(IMediator mediator, ICurrentUserService currentUserService, INotificationService notificationService, ILogger<DataBrokerController> logger, IConfiguration configuration, IMessageBusService messageBusService, IOptions<AzureServiceBusOptions> azureServiceBusOptions)
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
            _logger = logger;
            _configuration = configuration;
            _messageBusService = messageBusService;            
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _actor = $"{_currentUserService.UserId}:{_currentUserService.UserName}";
            _notificationService = notificationService;
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetDataBrokerUser(CancellationToken cancellationToken)
        {
            try
            {
                var userEmail = _currentUserService.Email;

                var predicates = new List<Expression<Func<DataBrokerUser, bool>>>
                {
                    u => u.LoginEmail == userEmail
                };

                var query = new GenericQueryList<DataBrokerUser, DataBrokerUserDto>(
                    predicates: predicates
                );

                var userDto = await _mediator.Send(query, cancellationToken);

                if (userDto != null)
                {
                    Expression<Func<CPPA.Domain.Entities.CpaaAdmin.DataBroker, object>>[] includes =
                    {
                        e => e.FinancialYear,
                        e => e.StatusCode,
                        e => e.DataBrokerKeys,
                        e => e.DatabrokerPayments,
                        e => e.DataBrokerQuestionAnswers,
                        e => e.DataBrokerKeyPreferences
                    };

                    var query2 = new GetEntityByIdQuery<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerDto>(userDto.DatabrokerId, includes);
                    userDto.Databroker = await _mediator.Send(query2, cancellationToken);

                    if(userDto.Databroker != null)
                    {
                        var yearQuery = new GenericQueryList<FinancialYear, FinancialYearDto>(
                        predicates: new List<Expression<Func<FinancialYear, bool>>>
                        {
                            u => u.Year == DateTime.Now.Year
                        }
                        );

                        var finYearDto = await _mediator.Send(yearQuery, cancellationToken);

                        userDto.Databroker.FinancialYearId = finYearDto.Id;
                    }

                    if (userDto.Databroker.DataBrokerKeys != null &&
                       userDto.Databroker.DataBrokerKeys.Any())
                    {
                        userDto.Databroker.DataBrokerKeys = userDto.Databroker.DataBrokerKeys
                            .Where(k => k.EndDate == null)
                            .OrderByDescending(k => k.CreatedAt) // or CreatedAt if available
                            .Take(1)
                            .ToList();
                    }
                }

                await _messageBusService.PublishAsync(
                    message: $"DataBrokerUserFetched|{_actor}",
                    payload: userDto,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Get failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpGet("payments/{id:guid}")]
        public async Task<IActionResult> GetDataBrokerPayments(Guid Id, CancellationToken cancellationToken)
        {
            try
            {

                var filters = new List<FilterCondition>
            {
                new FilterCondition
                {
                    PropertyName = "DatabrokerId",
                    Operator = FilterOperator.Equals,
                    Value = Id,
                }

            };

                Expression<Func<CPPA.Domain.Entities.CpaaAdmin.DatabrokerPayment, object>>[] includes =
                  {
                        e => e.FinancialYear,
                        e => e.PaymentStatus,
                        e => e.PaymentType,
                    };

                var query = new ListEntitiesQuery<DatabrokerPayment, DatabrokerPaymentDto>(1, int.MaxValue, filters, includes);

                var userDto = await _mediator.Send(query, cancellationToken);

                await _messageBusService.PublishAsync(
                    message: $"DataBrokerPaymentFetched|{_actor}",
                    payload: userDto,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(userDto.Items);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Get failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetDataBroker(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                Expression<Func<CPPA.Domain.Entities.CpaaAdmin.DataBroker, object>>[] includes =
                {
                    e => e.StatusCode,
                    e => e.DataBrokerKeys,
                    e => e.DatabrokerPayments,
                    e => e.DataBrokerQuestionAnswers,
                };

                var query = new GetEntityByIdQuery<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerDto>(id, includes);
                var dataBrokerDto = await _mediator.Send(query, cancellationToken);

                await _messageBusService.PublishAsync(
                    message: $"DataBrokerFetched|{_actor}",
                    payload: dataBrokerDto,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(dataBrokerDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Get failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpPost("user")]
        public async Task<IActionResult> CreateDataBrokerUser([FromBody] DataBrokerUserCreateDto dataBrokerUserDto, CancellationToken cancellationToken)
        {
            await _messageBusService.PublishAsync(dataBrokerUserDto, _azureServiceBusOptions.TopicName);
            if (dataBrokerUserDto == null)
            {
                return BadRequest(new { errorMessage = "Data Broker User DTO cannot be null." });
            }
            try
            {

                var existingBusinessEmailQuery = new GenericQueryList<CPPA.Domain.Entities.CpaaAdmin.DataBrokerUser, DataBrokerUserDto>(new List<Expression<Func<CPPA.Domain.Entities.CpaaAdmin.DataBrokerUser, bool>>>
                {
                   // u => u.PrimaryEmailAddress == dataBrokerUserDto.Databroker.PrimaryEmailAddress
                    u => u.LoginEmail == dataBrokerUserDto.LoginEmail
                });

                var existingEmailDto = await _mediator.Send(existingBusinessEmailQuery, cancellationToken);
                if (existingEmailDto != null)
                {
                    return BadRequest(new DataBrokerUserCreateResponseDto { Message = "Login email address already exists", BusinessEmailAlreadyExist = true, Success = false });
                }

                var predicates = new List<Expression<Func<DataBrokerUser, bool>>>
                {
                    u => u.OrganizationEinTin == dataBrokerUserDto.OrganizationEinTin
                };

                var includes = new List<Expression<Func<DataBrokerUser, object>>>
                {
                    u => u.Databroker,
                };

                //check if DataBroker with same EIN/TIN already registered
                var existingQuery = new GenericQueryList<DataBrokerUser, DataBrokerUserDto>(predicates, includes);

                // dataBrokerUserDto.Databroker.Address = JsonConvert.SerializeObject(dataBrokerUserDto.Databroker.AddressFields);

                var existingUserDto = await _mediator.Send(existingQuery, cancellationToken);
                if (existingUserDto != null)
                {
                    //link the existing DataBroker to the new DataBrokerUser
                    dataBrokerUserDto.DatabrokerId = existingUserDto.DatabrokerId;
                    //  dataBrokerUserDto.Databroker = null; // Clear DataBroker to avoid duplication

                    var command = new CreateEntityCommand<DataBrokerUser, DataBrokerUserCreateDto, Guid>(dataBrokerUserDto);
                    var result = await _mediator.Send(command, cancellationToken);

                    await _messageBusService.PublishAsync(
                    message: $"DataBrokerUserCreated|{_actor}",
                    payload: dataBrokerUserDto,
                    topicName: _azureServiceBusOptions.TopicName);

                    await sendEmail(dataBrokerUserDto, cancellationToken);

                    return Ok(result);
                }
                else
                {
                    //create a new DataBroker and link it to the DataBrokerUser
                    dataBrokerUserDto.Databroker.StatusCodeId = DataBrokerStatusIds.PendingApproval;
                    dataBrokerUserDto.Databroker.FinancialYearId = new Guid("AA1D3C92-BB8E-4BC7-B8DE-F5414E2A2B35"); //TODO: this line is hardcoded for now, need to remove after removing the column from DB
                    dataBrokerUserDto.Databroker.RegistrationDate = DateTime.Now.Date;

                    var command = new CreateEntityCommand<DataBrokerUser, DataBrokerUserCreateDto, Guid>(dataBrokerUserDto);

                    var result = await _mediator.Send(command, cancellationToken);

                    await _messageBusService.PublishAsync(
                    message: $"DataBrokerCreatedAndLinkedToUser|{_actor}",
                    payload: dataBrokerUserDto,
                    topicName: _azureServiceBusOptions.TopicName);

                    await sendEmail(dataBrokerUserDto, cancellationToken);

                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Create failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateDataBroker([FromBody] DataBrokerUpdateDto dataBrokerDto, CancellationToken cancellationToken)
        {
            if (dataBrokerDto == null)
            {
                return BadRequest(new { errorMessage = "Data Broker DTO cannot be null." });
            }
            try
            {
                var query = new GetEntityByIdQuery<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerReadDto>(dataBrokerDto.Id);
                var dataBrokerBeforeUpdate = await _mediator.Send(query, cancellationToken);

                dataBrokerBeforeUpdate.Address = dataBrokerDto.Address;
                dataBrokerBeforeUpdate.BusinessName = dataBrokerDto.BusinessName;
                dataBrokerBeforeUpdate.PrimaryPhoneNumber = dataBrokerDto.PrimaryPhoneNumber;
                dataBrokerBeforeUpdate.SecondaryPhoneNumber = dataBrokerDto.SecondaryPhoneNumber;
                dataBrokerBeforeUpdate.PointOfContactPhoneNumber = dataBrokerDto.PointOfContactPhoneNumber;
                dataBrokerBeforeUpdate.PointOfContactFirstName = dataBrokerDto.PointOfContactFirstName;
                dataBrokerBeforeUpdate.PointOfContactLastName = dataBrokerDto.PointOfContactLastName;
                dataBrokerBeforeUpdate.PrimaryWebSite = dataBrokerDto.PrimaryWebSite;
                dataBrokerBeforeUpdate.SecondaryLastName = dataBrokerDto.SecondaryLastName;
                dataBrokerBeforeUpdate.PointOfContactMiddleName = dataBrokerDto.PointOfContactMiddleName;
                dataBrokerBeforeUpdate.OrganizationName = dataBrokerDto.OrganizationName;
                dataBrokerBeforeUpdate.SecondaryEmailAddress = dataBrokerDto.SecondaryEmailAddress;
                dataBrokerBeforeUpdate.SecondaryFirstName = dataBrokerDto.SecondaryFirstName;
                dataBrokerBeforeUpdate.SecondaryLastName = dataBrokerDto.SecondaryLastName;
                dataBrokerBeforeUpdate.LookUpTypeId = null;
                dataBrokerBeforeUpdate.AdditionalInformations = dataBrokerDto.AdditionalInformations;
                dataBrokerBeforeUpdate.PaymentMethod = dataBrokerDto.PaymentMethod;
                dataBrokerBeforeUpdate.JobTitle = dataBrokerDto.JobTitle;
                dataBrokerBeforeUpdate.FNName = dataBrokerDto.FNName;
                dataBrokerBeforeUpdate.SignDate = dataBrokerDto.SignDate;


                var command = new UpdateEntityCommand<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerReadDto>(dataBrokerBeforeUpdate);
                var response = await _mediator.Send(command, cancellationToken);

                await _messageBusService.PublishAsync<DataBrokerReadDto, DataBrokerUpdateDto>(
                    messageType: $"DataBrokerUpdated|{_actor}",
                    oldPayload: dataBrokerBeforeUpdate,
                    newPayload: dataBrokerDto,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Create failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpGet("snapshot/{id}")]
        public async Task<IActionResult> DataBrokerSnapshot(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var query = new DataBrokerSnapshotQuery(id);
                var result = await _mediator.Send(query, cancellationToken);

                await _messageBusService.PublishAsync(
                    message: $"DataBrokerSnapshotFetched|{_actor}",
                    payload: result,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError($"DataBroker Snapshot failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpGet("annualregistrationquestions")]
        public async Task<IActionResult> GetAnnualRegistrationQuestions(CancellationToken cancellationToken = default)
        {
            //var userEmail = _currentUserService.Email;

            //var predicates = new List<Expression<Func<DataBrokerQuestion, bool>>>
            //    {
            //        u => !u.HasParentQuestion,
            //        u => u.FinancialYear.Year == DateTime.Now.Year
            //    };
            //var includes = new List<Expression<Func<DataBrokerQuestion, object>>>
            //    {
            //        u => u.ChildQuestions,
            //    };

            var yearQuery = new GenericQueryList<FinancialYear, FinancialYearDto>(
                predicates: new List<Expression<Func<FinancialYear, bool>>>
                {
                    u => u.Year == DateTime.Now.Year
                }
            );

            var finYearDto = await _mediator.Send(yearQuery, cancellationToken);

            var filters = new List<FilterCondition>
            {
                new FilterCondition
                {
                    PropertyName = "HasParentQuestion",
                    Operator = FilterOperator.Equals,
                    Value = false,
                    LogicalConnector = "AND"
                },
                new FilterCondition
                {
                    PropertyName = "FinancialYearId",
                    Operator = FilterOperator.Equals,
                    Value = finYearDto.Id,
                }
            };

            Expression<Func<DataBrokerQuestion, object>>[] includes =
            {
                e => e.ChildQuestions,
            };

            var query = new ListEntitiesQuery<DataBrokerQuestion, DataBrokerQuestionDto>(
                pageNumber: 1,
                pageSize: 100,
                filters: filters,
                includes: includes);

            var result = await _mediator.Send(query, cancellationToken);

            await _messageBusService.PublishAsync(
                message: $"AnnualRegistrationQuestionsFetched|{_actor}",
                payload: result.Items,
                topicName: _azureServiceBusOptions.TopicName);

            return Ok(result.Items);
        }

        [HttpGet("annualregistrationanswers/{id}")]
        public async Task<IActionResult> GetAnnualRegistrationAnswers(Guid id, CancellationToken cancellationToken = default)
        {
            var yearQuery = new GenericQueryList<FinancialYear, FinancialYearDto>(
                predicates: new List<Expression<Func<FinancialYear, bool>>>
                {
                    u => u.Year == DateTime.Now.Year
                }
            );

            var finYearDto = await _mediator.Send(yearQuery, cancellationToken);

            var filters = new List<FilterCondition>
            {
                new FilterCondition
                {
                    PropertyName = "DataBrokerId",
                    Operator = FilterOperator.Equals,
                    Value = id,
                    LogicalConnector = "AND"
                },
                new FilterCondition
                {
                    PropertyName = "FinancialYearId",
                    Operator = FilterOperator.Equals,
                    Value = finYearDto.Id,
                }
            };

            var query = new ListEntitiesQuery<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto>(
                pageNumber: 1,
                pageSize: 100,
                filters: filters);

            var result = await _mediator.Send(query, cancellationToken);

            await _messageBusService.PublishAsync(
                message: $"AnnualRegistrationAnswersFetched|{_actor}",
                payload: result.Items,
                topicName: _azureServiceBusOptions.TopicName);

            return Ok(result.Items);
        }

        [HttpPost("annualregistrationanswers")]
        public async Task<IActionResult> SaveAnnualRegistrationAnswers([FromBody] List<DataBrokerQuestionAnswerDto> answers, CancellationToken cancellationToken = default)
        {
            if (answers == null || answers.Count == 0)
            {
                return BadRequest(new { errorMessage = "No answers found." });
            }

            List<DataBrokerQuestionAnswerDto> answersBeforeSave = new List<DataBrokerQuestionAnswerDto>();

            try
            {
                foreach (var answer in answers)
                {
                    if (Guid.Empty == answer.Id)
                    {
                        var command = new CreateEntityCommand<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto, Guid>(answer);
                        var result = await _mediator.Send(command, cancellationToken);
                        answersBeforeSave.Add(answer);
                    }
                    else
                    {
                        var query = new GetEntityByIdQuery<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto>(answer.Id);
                        var answerBeforeUpdate = await _mediator.Send(query, cancellationToken);
                        answersBeforeSave.Add(answerBeforeUpdate);

                        var command = new UpdateEntityCommand<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto>(answer);
                        var result = await _mediator.Send(command, cancellationToken);
                    }
                }

                //if Registration date is not set, set it after every annual registration
                //var dataBrokerId = answers.FirstOrDefault()?.DataBrokerId;
                //var dbQuery = new GetEntityByIdQuery<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerUpdateDto>(dataBrokerId.Value);
                //var dataBroker = await _mediator.Send(dbQuery, cancellationToken);

                //if (dataBroker.RegistrationDate == null || dataBroker.RegistrationDate.Value.Year != DateTime.Now.Year)
                //{
                //    //dataBroker.RegistrationDate = DateTime.Now.Date;
                //    //var command = new UpdateEntityCommand<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerUpdateDto>(dataBroker);
                //    //var result = await _mediator.Send(command, cancellationToken);
                //}

                await _messageBusService.PublishAsync<List<DataBrokerQuestionAnswerDto>, List<DataBrokerQuestionAnswerDto>>(
                    messageType: $"AnnualRegistrationAnswersFetched|{_actor}",
                    oldPayload: answersBeforeSave,
                    newPayload: answers,
                    topicName: _azureServiceBusOptions.TopicName
                    );

                return Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker SaveAnnualRegistrationAnswers failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("datapreferenceoptions")]
        public async Task<IActionResult> GetDataPreferenceOptions(CancellationToken cancellationToken = default)
        {

            var filters = new List<FilterCondition>
            {
                new FilterCondition
                {
                    PropertyName = "StatusTypeId",
                    Operator = FilterOperator.Equals,
                    Value = LookUpTypeIds.DataPreferenceCode,
                    LogicalConnector = ""
                }
            };

            var query = new ListEntitiesQuery<LookUpCode, LookUpCodeDto>(
                pageNumber: 1,
                pageSize: 100,
                filters: filters,
                includes: null);

            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result.Items);
        }

        [HttpGet("requestkey/{id}")]
        public async Task<IActionResult> GetRequestKey(Guid id, CancellationToken cancellationToken = default)
        {
            Expression<Func<DataBrokerKey, object>>[] includes =
                {
                    e => e.DataBrokerKeyPreferences
                };

            var query = new GetEntityByIdQuery<DataBrokerKey, DataBrokerKeyDto>(id, includes);
            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result);
        }

        
        [HttpPost("createrequestkey")]
        public async Task<IActionResult> CreateRequestKey([
           FromBody] DataBrokerKeyCreateDto brokerKeyDto,
           CancellationToken cancellationToken = default)
        {
            if(brokerKeyDto is null ||  brokerKeyDto.DataBrokerId == Guid.Empty)
            {
                return BadRequest("DataBrokerId is required");
            }

            try
            {
                var isCreateFirstKey = ( brokerKeyDto.Id == null || brokerKeyDto.Id == Guid.Empty);

                if (!isCreateFirstKey && brokerKeyDto.Id.HasValue)
                {
                    var query = new GetEntityByIdQuery<DataBrokerKey, DataBrokerKeyDto>((Guid)brokerKeyDto.Id);
                    var updateApiKey = await _mediator.Send(query, cancellationToken);

                    updateApiKey.EndDate = DateTime.UtcNow;
                    var command = new UpdateEntityCommand<DataBrokerKey, DataBrokerKeyDto>(updateApiKey);
                    var result = await _mediator.Send(command, cancellationToken);
                }

                var newApiKey = new DataBrokerKeyCreateDto
                {
                    Id = Guid.NewGuid(),
                    DataBrokerId = brokerKeyDto.DataBrokerId,
                    BrokerKey = Guid.NewGuid().ToString(),
                    StartDate = DateTime.UtcNow,
                    EndDate = null,
                    StatusCodeId = DataBrokerStatusIds.Approved
                };

                var newKeyId = await _mediator.Send(
                new CreateEntityCommand<DataBrokerKey, DataBrokerKeyCreateDto, Guid>(newApiKey),
                cancellationToken);

                await _messageBusService.PublishAsync(
                message: $"NewApiKeyCreated|{_actor}",
                payload: newApiKey,
                topicName: _azureServiceBusOptions.TopicName);

                return Ok(newKeyId);
            }
            catch (Exception ex) {
                _logger.LogError($"DataBroker Key Creation failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpPut("updatedatapreferenceoptions")]
        public async Task<IActionResult> CreateOrUpdateDataBrokerListPreferenecs([FromBody] DataBrokerKeyPreferencesUpdateDto brokerKeyPreferencesUpdateDto, CancellationToken cancellationToken = default)
        {
            if (brokerKeyPreferencesUpdateDto is null || brokerKeyPreferencesUpdateDto.DataBrokerId == Guid.Empty) {
                return BadRequest("Valid DataBrokerId and Payload are required");
;            }

            try
            {
                var newDataBorkerPrefereneceCodes = brokerKeyPreferencesUpdateDto
                .DataBrokerKeyPreferences
                .Select(p => p.DataPreferenceCodeId)
                .Distinct()
                .ToHashSet();

                var filters = new List<FilterCondition>
            {
                new FilterCondition
                {
                    PropertyName = "DataBrokerId",
                    Operator = FilterOperator.Equals,
                    Value = brokerKeyPreferencesUpdateDto.DataBrokerId,
                    LogicalConnector = ""
                }
            };

                var listQuery = new ListEntitiesNoTrackingQuery<DataBrokerKeyPreference, DataBrokerKeyPreferenceDto>(
                    pageNumber: 1,
                    pageSize: 100,
                    filters: filters,
                    includes: null);

                var queryResult = await _mediator.Send(listQuery, cancellationToken);
                var existing = queryResult.Items ?? new List<DataBrokerKeyPreferenceDto>();

                var existingDataBrokerPreferenceByCode = existing.ToDictionary(e => e.DataPreferenceCodeId, e => e);

                var existingDataBrokerPreferenceCodes = existingDataBrokerPreferenceByCode
                    .Keys.ToHashSet();

                var dataBrokerPreferencesToDelete = existingDataBrokerPreferenceCodes.Except(newDataBorkerPrefereneceCodes).ToList();
                var dataBrokerPreferenceIdsToDelete = dataBrokerPreferencesToDelete.Select(code => existingDataBrokerPreferenceByCode[code].Id).ToList();

                var dataBrokerPreferencesToAdd = newDataBorkerPrefereneceCodes.Except(existingDataBrokerPreferenceCodes).ToList();
                var dataBrokerPreferencesToAddDtos = dataBrokerPreferencesToAdd.Select(
                    code => new DataBrokerKeyPreferenceDto
                    {
                        DataBrokerId = brokerKeyPreferencesUpdateDto.DataBrokerId,
                        DataPreferenceCodeId = code,
                        DataBrokerKeyId = null
                    }
                    );

                foreach (var id in dataBrokerPreferenceIdsToDelete)
                {
                    await _mediator.Send(new DeleteEntityCommand<DataBrokerKeyPreference>((Guid)id), cancellationToken);
                }

                foreach (var dto in dataBrokerPreferencesToAddDtos)
                {
                    var result = await _mediator.Send(
                        new CreateEntityCommand<DataBrokerKeyPreference, DataBrokerKeyPreferenceDto, Guid>(dto), cancellationToken);
                }

                await _messageBusService.PublishAsync(
                    message: $"NewApiKeyCreated|{_actor}",
                    payload: brokerKeyPreferencesUpdateDto,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok("DataBrokerPreferencesUpdatedSuccessfully");
            }
            catch (Exception ex) {
                _logger.LogError($"DataBroker List Preferences Update Failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpPost("makepayment")]
        public async Task<IActionResult> MakePayment([FromBody] DatabrokerPaymentCreateDto payment, CancellationToken cancellationToken = default)
        {
            try
            {
                var yearQuery = new GenericQueryList<FinancialYear, FinancialYearDto>(
                predicates: new List<Expression<Func<FinancialYear, bool>>>
                    {
                        u => u.Year == DateTime.Now.Year
                    }
                );

                var finYearDto = await _mediator.Send(yearQuery, cancellationToken);

                payment.FinancialYearId = finYearDto.Id;
                var command = new CreateEntityCommand<DatabrokerPayment, DatabrokerPaymentCreateDto, Guid>(payment);
                await _mediator.Send(command, cancellationToken);

                await _messageBusService.PublishAsync(
                    message: $"DataBrokerMakePayment|{_actor}",
                    payload: payment,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Create failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpPost("UpdateDatabrokerStatus")]
        public async Task<IActionResult> UpdateDatabrokerStatus([FromBody] DatabrokerUpdateStatusDto req, CancellationToken cancellationToken = default)
        {
            try
            {
                var query = new GetEntityByIdQuery<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerReadDto>(req.DatabrokerId);
                var dataBrokerBeforeUpdate = await _mediator.Send(query, cancellationToken);

                dataBrokerBeforeUpdate.StatusCodeId = req.DatabrokerStatus;

                dataBrokerBeforeUpdate.RegistrationDate = DateTime.Now.Date;
                var command_Status = new UpdateEntityCommand<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerReadDto>(dataBrokerBeforeUpdate);
                var response_Status = await _mediator.Send(command_Status, cancellationToken);


                return Ok();

            } catch(Exception ex)
            {
                _logger.LogError($"UpdateDatabrokerStatus Update failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
            
        }

        [HttpPost("CreateOrUpdateAdditionalInformation")]
        public async Task<IActionResult> CreateOrUpdateDatabrokerAdditionalInformation([FromBody] DatabrokerAdditionalInformationCreateOrUpdateDto databroker_addinfo, CancellationToken cancellationToken = default)
        {
            try
            {

                var yearQuery = new GenericQueryList<FinancialYear, FinancialYearDto>(
                predicates: new List<Expression<Func<FinancialYear, bool>>>
                    {
                        u => u.Year == DateTime.Now.Year
                    }
                );
                var finYearDto = await _mediator.Send(yearQuery, cancellationToken);
                databroker_addinfo.FinancialYearId = finYearDto.Id;


                var query = new GetEntityByIdQuery<DatabrokerAdditionalInformation, DatabrokerAdditionalInformation>(databroker_addinfo.Id);
                var existing_object = await _mediator.Send(query, cancellationToken);


                if (existing_object != null)
                {
                    existing_object.AdditionalInformation = databroker_addinfo.AdditionalInformation;
                    existing_object.DateSign = databroker_addinfo.DateSign;
                    existing_object.Name = databroker_addinfo.Name;
                    existing_object.JobTitle = databroker_addinfo.JobTitle;
                    existing_object.PaymentMethod = databroker_addinfo.PaymentMethod;
                    

                    var databrokerCommand = new UpdateEntityCommand<DatabrokerAdditionalInformation, DatabrokerAdditionalInformation>(existing_object);
                    var response = await _mediator.Send(databrokerCommand, cancellationToken);
                } else
                {

                    var command = new CreateEntityCommand<DatabrokerAdditionalInformation, DatabrokerAdditionalInformationCreateOrUpdateDto, Guid>(databroker_addinfo);
                    await _mediator.Send(command, cancellationToken);
                }


                return Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBrokerAdditionalInfomation Create failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpGet("AdditionalInformation/{id:guid}")]
        public async Task<IActionResult> GetAdditionalInformationByDatabroker(Guid Id, CancellationToken cancellationToken)
        {
            try
            {

                var filters = new List<FilterCondition>
            {
                new FilterCondition
                {
                    PropertyName = "DatabrokerId",
                    Operator = FilterOperator.Equals,
                    Value = Id,
                }

            };

                Expression<Func<CPPA.Domain.Entities.CpaaAdmin.DatabrokerAdditionalInformation, object>>[] includes =
                  {
                        e => e.FinancialYear,
                    };

                var query = new ListEntitiesQuery<DatabrokerAdditionalInformation, DatabrokerAdditionalInformationDto>(1, int.MaxValue, filters, includes);

                var response = await _mediator.Send(query, cancellationToken);

                await _messageBusService.PublishAsync(
                    message: $"DataBrokerAdditionalInformationFetched|{_actor}",
                    payload: response,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(response.Items.FirstOrDefault());
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Get AdditionalInformation failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }


        private async Task sendEmail(DataBrokerUserCreateDto dataBrokerUserDto, CancellationToken cancellationToken)
        {
            var templateQuery = new ListEntitiesQuery<CommunicationTemplate, CommunicationTemplateReadDto>(
              pageNumber: 1,
              pageSize: int.MaxValue,
              filters: null
          );
            var templateQueryResult = await _mediator.Send(templateQuery, cancellationToken);

            var templateId = templateQueryResult.Items
                               .FirstOrDefault(x => string.Equals(x.TemplateName, "Account creation request received", StringComparison.OrdinalIgnoreCase));
            var EmailtemplateQuery = new GetEntityByIdQuery<CommunicationTemplate, CommunicationTemplateReadDto>(templateId.Id);

            var emailTemplate = await _mediator.Send(EmailtemplateQuery, cancellationToken);

            var formatter = new EmailTemplateFormatter(emailTemplate.Subject, emailTemplate.Body);
            var dataBroker = dataBrokerUserDto.Databroker;
            var placeholders = new Dictionary<string, string>
                    {
                        { "BusinessName", dataBroker?.BusinessName },
                        { "Year", DateTime.UtcNow.Year.ToString() },
                        { "NextYear", (DateTime.UtcNow.Year + 1).ToString() },
                        { "DueDate", new DateTime(DateTime.UtcNow.Year, 01, 31).ToString("MMMM dd, yyyy") },
                        { "StartDate", new DateTime(DateTime.UtcNow.Year + 1, 8, 1).ToString("MMMM dd, yyyy") }
                    };

            string subject = formatter.FormatSubject(placeholders);
            string body = formatter.FormatBody(placeholders);

            var emails = _configuration["Admin:Emails"];

            if (!string.IsNullOrEmpty(emails))
            {
                foreach (var email in emails.Split(';'))
                {
                    if (!string.IsNullOrEmpty(email))
                    {
                        await _notificationService.SendEmailAsync(email, subject, body, true);
                    }
                }
            }
        }

    }
}
