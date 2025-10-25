using AutoMapper;
using CPPA.Application.Common.CQRS;
using CPPA.Application.Common.CQRS.Consumer;
using CPPA.Application.Common.Results;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Infrastructure.Messaging;
using CPPA.Infrastructure.Zendesk;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.DTOs.Security;
using CPPA.SharedKernel.DTOs.Zendesk;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;

namespace CPPA.DROP.Admin.API.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    public class ConsumerController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMessageBusService _messageBusService;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
        private readonly ILogger<ConsumerController> _logger;
        private readonly string _actor;
        private readonly IZendeskService _zendeskService;


        public ConsumerController(
            IMediator mediator,
            IMessageBusService messageBusService,
            IOptions<AzureServiceBusOptions> azureServiceBusOptions,
            ILogger<ConsumerController> logger,
            ICurrentUserService currentUserService,
            IZendeskService zendeskService
        )
        {
            _mediator = mediator;
            _messageBusService = messageBusService;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _logger = logger;
            _actor = $"{currentUserService?.UserId}:{currentUserService?.UserName}";
            _zendeskService = zendeskService;
        }
        [HttpPost("UpdateExcludedBrokers")]
        public async Task<IActionResult> UpdateExcludedBrokers([FromBody] UpdateExcludedBrokersRequestDto updateData, CancellationToken cancellationToken)
        {
            try
            {
                if (updateData == null)
                {
                    return BadRequest("Invalid data.");
                }

                int insertCount = 0;
                int deleteCount = 0;

                // Handle insertions
                foreach (var item in updateData.ToInsert)
                {
                    var predicates = new List<Expression<Func<DropRequestExcludedDataBroker, bool>>>
                    {
                        d => d.DropRequestId == item.RequestId && d.DataBrokerId == item.DataBrokerId
                    };

                    var includes = new List<Expression<Func<DropRequestExcludedDataBroker, object>>>
                        {
                            d => d.DataBroker,
                            d => d.DropRequest
                        };

                    var existingQuery = new GenericQueryList<DropRequestExcludedDataBroker, DropRequestExcludedDataBrokerDto>(predicates, includes);
                    var existingDto = await _mediator.Send(existingQuery, cancellationToken);

                    if (existingDto == null)
                    {
                        var createDto = new DropRequestExcludedDataBrokerDto
                        {
                            RequestId = item.RequestId,
                            DataBrokerId = item.DataBrokerId
                        };

                        var createCommand = new CreateEntityCommand<DropRequestExcludedDataBroker, DropRequestExcludedDataBrokerDto, Guid>(createDto);
                        await _mediator.Send(createCommand, cancellationToken);
                        insertCount++;
                    }
                }

                // Handle deletions
                foreach (var item in updateData.ToDelete)
                {

                    var repository = HttpContext.RequestServices.GetRequiredService<IGenericRepository<DropRequestExcludedDataBroker>>();


                    var queryable = await repository.GetQueryable();
                    var existingEntity = await queryable
                        .Where(d => d.DropRequestId == item.RequestId && d.DataBrokerId == item.DataBrokerId)
                        .Select(d => new { d.Id }) // Only select the ID
                        .FirstOrDefaultAsync(cancellationToken);

                    if (existingEntity != null)
                    {
                        // Use DeleteEntityCommandHandler with just the ID
                        var deleteCommand = new DeleteEntityCommand<DropRequestExcludedDataBroker>(existingEntity.Id);
                        await _mediator.Send(deleteCommand, cancellationToken);
                        deleteCount++;
                    }
                }

                var result = $"{deleteCount} databrokers selection updated & {insertCount} databrokers unselection updated";
                await _messageBusService.PublishAsync(
                        message: $"ExcludedDataBrokersUpdated|{_actor}",
                        payload: new
                        {
                            Inserted = insertCount,
                            Deleted = deleteCount,
                            RequestId = updateData.ToInsert.FirstOrDefault()?.RequestId ?? updateData.ToDelete.FirstOrDefault()?.RequestId
                        },
                        topicName: _azureServiceBusOptions.TopicName
                        );
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"UpdateExcludedBrokers failed: {ex.Message}");

                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                var query = new GetEntityByIdQuery<Domain.Entities.Consumer.Consumer, ConsumerReadDto>(id);
                var result = await _mediator.Send(query, cancellationToken);

                if (result == null)
                {
                    await _messageBusService.PublishAsync(
                        message: $"ConsumerNotFound|{_actor}",
                        payload: new { ConsumerId = id },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return NotFound(new { message = "Consumer not found" });
                }

                await _messageBusService.PublishAsync(
                    message: $"ConsumerFetchedById|{_actor}",
                    payload: new { ConsumerId = id },
                    topicName: _azureServiceBusOptions.TopicName
                );
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Consumer Get failed: {ex.Message}");
                await _messageBusService.PublishAsync(
                    message: $"ConsumerFetchedByIdError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while fetching consumer", error = ex.Message });
            }
        }

        [HttpPost("getlist")]
        public async Task<IActionResult> GetConsumers(
            [FromBody] ConsumerListRequestDto request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = new ListEntitiesQuery<Domain.Entities.Consumer.Consumer, ConsumerReadDto>(
                    request.PageNumber,
                    request.PageSize);

                var result = await _mediator.Send(query, cancellationToken);
                await _messageBusService.PublishAsync(
                    message: $"ConsumersListFetched|{_actor}",
                    payload: new { Count = result?.Items?.Count ?? 0 },
                    topicName: _azureServiceBusOptions.TopicName
                );
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Consumers List Get failed: {ex.Message}");
                await _messageBusService.PublishAsync(
                    message: $"ConsumersListFetchedError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while fetching consumers list", error = ex.Message });
            }
        }

        [HttpPost("PostConsumerProfile")]
        public async Task<IActionResult> PostConsumerProfile([FromBody] ConsumerIdentityFormDto consumerIdentityForm, CancellationToken cancellationToken)
        {
            try
            {
                // Check if all fields are empty, but allow agent data only submissions
                bool hasConsumerData = (consumerIdentityForm.ZipCodes?.Count ?? 0) > 0 ||
                                      (consumerIdentityForm.PhoneNumbers?.Count ?? 0) > 0 ||
                                      (consumerIdentityForm.EmailAddresses?.Count ?? 0) > 0 ||
                                      (consumerIdentityForm.DeviceIdentifiers?.Count ?? 0) > 0 ||
                                      (consumerIdentityForm.MAIDs?.Count ?? 0) > 0 ||
                                      (consumerIdentityForm.TVIDs?.Count ?? 0) > 0 ||
                                      (consumerIdentityForm.VINs?.Count ?? 0) > 0 ||
                                      (consumerIdentityForm.Names?.Count ?? 0) > 0;

                bool hasAgentData = consumerIdentityForm.AuthorizedAgent && consumerIdentityForm.Agents != null;
                bool hasExistingAgentToDeactivate = !consumerIdentityForm.AuthorizedAgent && consumerIdentityForm.Agents != null;

                if (!hasConsumerData && !hasAgentData && !hasExistingAgentToDeactivate)
                {
                    await _messageBusService.PublishAsync(
                        message: $"UpdateDropRequestConsumerInfoBadRequest|{_actor}",
                        payload: "Consumer profile submission failed: all fields are empty.",
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return BadRequest(new { message = "Consumer profile submission failed: all fields are empty." });
                }

                // Process only new items (without DbId) to avoid duplicates, including agent data
                await ProcessNewItemsOnly(consumerIdentityForm, cancellationToken);

             
                var payload = new Dictionary<string, object>
                {
                    { "ConsumerGuid", consumerIdentityForm.ConsumerGuid }
                };

                // Add counts for new items
                var newNamesCount = consumerIdentityForm.Names?.Count(n => n.DbId != null) ?? 0;
                if (newNamesCount >= 1) payload.Add("NewNamesCount", newNamesCount);

                var newEmailsCount = consumerIdentityForm.EmailAddresses?.Count(e => e.DbId != null) ?? 0;
                if (newEmailsCount >= 1) payload.Add("NewEmailsCount", newEmailsCount);

                var newPhonesCount = consumerIdentityForm.PhoneNumbers?.Count(p => p.DbId != null) ?? 0;
                if (newPhonesCount >= 1) payload.Add("NewPhonesCount", newPhonesCount);

                var newZipCodesCount = consumerIdentityForm.ZipCodes?.Count(z => z.DbId != null) ?? 0;
                if (newZipCodesCount >= 1) payload.Add("NewZipCodesCount", newZipCodesCount);

                var newDevicesCount = consumerIdentityForm.DeviceIdentifiers?.Count(d => d.DbId != null) ?? 0;
                if (newDevicesCount >= 1) payload.Add("NewDevicesCount", newDevicesCount);

                var newMAIDsCount = consumerIdentityForm.MAIDs?.Count(m => m.DbId != null) ?? 0;
                if (newMAIDsCount >= 1) payload.Add("NewMAIDsCount", newMAIDsCount);

                var newTVIDsCount = consumerIdentityForm.TVIDs?.Count(t => t.DbId != null) ?? 0;
                if (newTVIDsCount >= 1) payload.Add("NewTVIDsCount", newTVIDsCount);

                var newVINsCount = consumerIdentityForm.VINs?.Count(v => v.DbId != null) ?? 0;
                if (newVINsCount >= 1) payload.Add("NewVINsCount", newVINsCount);

                

                await _messageBusService.PublishAsync(
                    message: $"DropRequestConsumerInfoUpdated|{_actor}",
                    payload: payload,
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(consumerIdentityForm);
            }
            catch (Exception ex)
            {
                _logger.LogError($"UpdateDropRequestConsumerInfo failed: {ex.Message}");
                await _messageBusService.PublishAsync(
                    message: $"UpdateDropRequestConsumerInfoError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while saving new items", error = ex.Message });
            }
        }

        [HttpPut("UpdateDeletionStatus")]
        public async Task<IActionResult> UpdateDeletionStatus([FromBody] UpdateDeletionStatusRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var command = new UpdateDeletionStatusCommand(request.ItemId, request.DeletionStatusId, request.EntityType);
                var result = await _mediator.Send(command, cancellationToken);

                if (result)
                {
                    await _messageBusService.PublishAsync(
                        message: $"DeletionStatusUpdated|{_actor}",
                        payload: new { ItemId = request.ItemId, EntityType = request.EntityType, DeletionStatusId = request.DeletionStatusId },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return Ok(new { message = "Deletion status updated successfully" });
                }

                return BadRequest(new { message = "Failed to update deletion status" });
            }
            catch (Exception ex)
            {
                _logger.LogError($"UpdateDeletionStatus failed: {ex.Message}");
                await _messageBusService.PublishAsync(
                    message: $"UpdateDeletionStatusError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while updating deletion status", error = ex.Message });
            }
        }



        [HttpGet("GetDropRequestByConsumerGuid")]
        public async Task<IActionResult> GetDropRequestByConsumerGuid([FromQuery] Guid consumerGuid, CancellationToken cancellationToken)
        {
            try
            {
                var query = new ListEntitiesQuery<DropRequest, DropRequestReadDto>(
                    pageNumber: 1,
                    pageSize: 100,
                    filters: new List<CPPA.SharedKernel.Filtering.FilterCondition>
                    {
                        new CPPA.SharedKernel.Filtering.FilterCondition
                        {
                            PropertyName = "ConsumerGuid",
                            Operator = CPPA.SharedKernel.Filtering.FilterOperator.Equals,
                            Value = consumerGuid
                        }
                    },
                    dr => dr.Status,
                    dr => dr.Status.StatusType,
                    dr => dr.DropRequestStatuses
                );

                var result = await _mediator.Send(query, cancellationToken);

                if (result == null || !result.Items.Any())
                {
                    return NoContent();
                }

                var mostRecentDropRequest = result.Items.OrderByDescending(dr => dr.CreatedAt).First();
                var response = new
                {
                    DropRequest = mostRecentDropRequest,
                    TotalCount = result.Items.Count
                };

                await _messageBusService.PublishAsync<object, DropRequestReadDto>(
                    messageType: $"MostRecentDropRequestRead|{_actor}",
                    oldPayload: null,
                    newPayload: mostRecentDropRequest,
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetMostRecentDropRequestByConsumerGuid failed: {ex.Message}");
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        private async Task ProcessNewItemsOnly(ConsumerIdentityFormDto consumerIdentityForm, CancellationToken cancellationToken)
        {
            // Process only new Names (without DbId)
            if (consumerIdentityForm.Names?.Count > 0)
            {
                var newNames = consumerIdentityForm.Names.Where(n => n.DbId == null).ToList();
                if (newNames != null && newNames.Count != 0)
                {
                    foreach (var nameDto in newNames)
                    {
                        if (await IsDuplicateName(consumerIdentityForm.ConsumerGuid, nameDto, cancellationToken))
                        {
                            continue; // Skip duplicates
                        }

                        nameDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var createCommand = new CreateEntityCommand<ConsumerName, ConsumerNameDto, Guid>(nameDto);
                        var newId = await _mediator.Send(createCommand, cancellationToken);
                        nameDto.DbId = newId;
                    }
                }
            }

            if (consumerIdentityForm.EmailAddresses?.Count > 0)
            {
                var newEmails = consumerIdentityForm.EmailAddresses.Where(e => e.DbId == null).ToList();
                if (newEmails != null && newEmails.Count != 0)
                {
                    foreach (var emailDto in newEmails)
                    {
                        if (await IsDuplicateEmail(consumerIdentityForm.ConsumerGuid, emailDto, cancellationToken))
                        {
                            continue;
                        }
                        emailDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var createCommand = new CreateEntityCommand<ConsumerEmail, ConsumerEmailDto, Guid>(emailDto);
                        var newId = await _mediator.Send(createCommand, cancellationToken);
                        emailDto.DbId = newId;
                    }
                }
            }

            if (consumerIdentityForm.PhoneNumbers?.Count > 0)
            {
                var newPhones = consumerIdentityForm.PhoneNumbers.Where(p => p.DbId == null).ToList();
                if (newPhones != null && newPhones.Count != 0)
                {
                    foreach (var phoneDto in newPhones)
                    {
                        if (await IsDuplicatePhone(consumerIdentityForm.ConsumerGuid, phoneDto, cancellationToken))
                        {
                            continue;
                        }
                        phoneDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var createCommand = new CreateEntityCommand<ConsumerPhone, ConsumerPhoneDto, Guid>(phoneDto);
                        var newId = await _mediator.Send(createCommand, cancellationToken);
                        phoneDto.DbId = newId;
                    }
                }
            }

            if (consumerIdentityForm.ZipCodes?.Count > 0)
            {
                var newZipCodes = consumerIdentityForm.ZipCodes.Where(z => z.DbId == null).ToList();
                if (newZipCodes != null && newZipCodes.Count != 0)
                {
                    foreach (var zipCodeDto in newZipCodes)
                    {
                        if (await IsDuplicateZipCode(consumerIdentityForm.ConsumerGuid, zipCodeDto, cancellationToken))
                        {
                            continue;
                        }
                        zipCodeDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var createCommand = new CreateEntityCommand<ConsumerZipCode, ConsumerZipCodeDto, Guid>(zipCodeDto);
                        var newId = await _mediator.Send(createCommand, cancellationToken);
                        zipCodeDto.DbId = newId;
                    }
                }
            }

            if (consumerIdentityForm.DeviceIdentifiers?.Count > 0)
            {
                var newDevices = consumerIdentityForm.DeviceIdentifiers.Where(d => d.DbId == null).ToList();
                if (newDevices != null && newDevices.Count != 0)
                {
                    foreach (var deviceDto in newDevices)
                    {
                        if (await IsDuplicateDevice(consumerIdentityForm.ConsumerGuid, deviceDto, cancellationToken))
                        {
                            continue;
                        }
                        deviceDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var createCommand = new CreateEntityCommand<ConsumerDevice, ConsumerDeviceDto, Guid>(deviceDto);
                        var newId = await _mediator.Send(createCommand, cancellationToken);
                        deviceDto.DbId = newId;
                    }
                }
            }

            if (consumerIdentityForm.MAIDs?.Count > 0)
            {
                var newMAIDs = consumerIdentityForm.MAIDs.Where(m => m.DbId == null).ToList();
                if (newMAIDs != null && newMAIDs.Count != 0)
                {
                    foreach (var maidDto in newMAIDs)
                    {
                        if (await IsDuplicateMAID(consumerIdentityForm.ConsumerGuid, maidDto, cancellationToken))
                        {
                            continue;
                        }
                        maidDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var createCommand = new CreateEntityCommand<ConsumerMAID, ConsumerMAIDDto, Guid>(maidDto);
                        var newId = await _mediator.Send(createCommand, cancellationToken);
                        maidDto.DbId = newId;
                    }
                }
            }

            if (consumerIdentityForm.TVIDs?.Count > 0)
            {
                var newTVIDs = consumerIdentityForm.TVIDs.Where(t => t.DbId == null).ToList();
                if (newTVIDs != null && newTVIDs.Count != 0)
                {
                    foreach (var tvidDto in newTVIDs)
                    {
                        if (await IsDuplicateTVID(consumerIdentityForm.ConsumerGuid, tvidDto, cancellationToken))
                        {
                            continue;
                        }
                        tvidDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var createCommand = new CreateEntityCommand<ConsumerTVID, ConsumerTVIDDto, Guid>(tvidDto);
                        var newId = await _mediator.Send(createCommand, cancellationToken);
                        tvidDto.DbId = newId;
                    }
                }
            }

            if (consumerIdentityForm.VINs?.Count > 0)
            {
                var newVINs = consumerIdentityForm.VINs.Where(v => v.DbId == null).ToList();
                if (newVINs != null && newVINs.Count != 0)
                {
                    foreach (var vinDto in newVINs)
                    {
                        if (await IsDuplicateVIN(consumerIdentityForm.ConsumerGuid, vinDto, cancellationToken))
                        {
                            continue;
                        }
                        vinDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var createCommand = new CreateEntityCommand<ConsumerVIN, ConsumerVINDto, Guid>(vinDto);
                        var newId = await _mediator.Send(createCommand, cancellationToken);
                        vinDto.DbId = newId;
                    }
                }
            }
        }

        private async Task<bool> IsDuplicateName(Guid consumerGuid, ConsumerNameDto nameDto, CancellationToken cancellationToken)
        {
            var predicates = new List<Expression<Func<ConsumerName, bool>>>
            {
                n => n.ConsumerGuid == consumerGuid &&
                     n.FirstName == nameDto.FirstName &&
                     n.LastName == nameDto.LastName &&
                     n.MiddleName == nameDto.MiddleName &&
                     n.Suffix == nameDto.Suffix
            };

            var query = new GenericQueryList<ConsumerName, ConsumerNameDto>(predicates, new List<Expression<Func<ConsumerName, object>>>());
            var result = await _mediator.Send(query, cancellationToken);
            return result != null;
        }

        private async Task<bool> IsDuplicateEmail(Guid consumerGuid, ConsumerEmailDto emailDto, CancellationToken cancellationToken)
        {
            var predicates = new List<Expression<Func<ConsumerEmail, bool>>>
            {
                e => e.ConsumerGuid == consumerGuid && e.Email == emailDto.Email
            };

            var query = new GenericQueryList<ConsumerEmail, ConsumerEmailDto>(predicates, new List<Expression<Func<ConsumerEmail, object>>>());
            var result = await _mediator.Send(query, cancellationToken);
            return result != null;
        }

        private async Task<bool> IsDuplicatePhone(Guid consumerGuid, ConsumerPhoneDto phoneDto, CancellationToken cancellationToken)
        {
            var predicates = new List<Expression<Func<ConsumerPhone, bool>>>
            {
                p => p.ConsumerGuid == consumerGuid && p.PhoneNumber == phoneDto.PhoneNumber
            };

            var query = new GenericQueryList<ConsumerPhone, ConsumerPhoneDto>(predicates, new List<Expression<Func<ConsumerPhone, object>>>());
            var result = await _mediator.Send(query, cancellationToken);
            return result != null;
        }

        private async Task<bool> IsDuplicateZipCode(Guid consumerGuid, ConsumerZipCodeDto zipCodeDto, CancellationToken cancellationToken)
        {
            var predicates = new List<Expression<Func<ConsumerZipCode, bool>>>
            {
                z => z.ConsumerGuid == consumerGuid && z.ZipCode == zipCodeDto.ZipCode
            };

            var query = new GenericQueryList<ConsumerZipCode, ConsumerZipCodeDto>(predicates, new List<Expression<Func<ConsumerZipCode, object>>>());
            var result = await _mediator.Send(query, cancellationToken);
            return result != null;
        }

        private async Task<bool> IsDuplicateDevice(Guid consumerGuid, ConsumerDeviceDto deviceDto, CancellationToken cancellationToken)
        {
            var predicates = new List<Expression<Func<ConsumerDevice, bool>>>
            {
                d => d.ConsumerGuid == consumerGuid && d.DeviceInfo == deviceDto.DeviceIdentifier
            };

            var query = new GenericQueryList<ConsumerDevice, ConsumerDeviceDto>(predicates, new List<Expression<Func<ConsumerDevice, object>>>());
            var result = await _mediator.Send(query, cancellationToken);
            return result != null;
        }

        private async Task<bool> IsDuplicateMAID(Guid consumerGuid, ConsumerMAIDDto maidDto, CancellationToken cancellationToken)
        {
            var predicates = new List<Expression<Func<ConsumerMAID, bool>>>
            {
                m => m.ConsumerGuid == consumerGuid && m.MAID == maidDto.MAID
            };
            var query = new GenericQueryList<ConsumerMAID, ConsumerMAIDDto>(predicates, new List<Expression<Func<ConsumerMAID, object>>>());
            var result = await _mediator.Send(query, cancellationToken);
            return result != null;
        }

        private async Task<bool> IsDuplicateVIN(Guid consumerGuid, ConsumerVINDto vinDto, CancellationToken cancellationToken)
        {
            var predicates = new List<Expression<Func<ConsumerVIN, bool>>>
            {
                v => v.ConsumerGuid == consumerGuid && v.VIN == vinDto.VIN
            };
            var query = new GenericQueryList<ConsumerVIN, ConsumerVINDto>(predicates, new List<Expression<Func<ConsumerVIN, object>>>());
            var result = await _mediator.Send(query, cancellationToken);
            return result != null;
        }

        private async Task<bool> IsDuplicateTVID(Guid consumerGuid, ConsumerTVIDDto tvidDto, CancellationToken cancellationToken)
        {
            var predicates = new List<Expression<Func<ConsumerTVID, bool>>>
            {
                t => t.ConsumerGuid == consumerGuid && t.TVID == tvidDto.TVID
            };
            var query = new GenericQueryList<ConsumerTVID, ConsumerTVIDDto>(predicates, new List<Expression<Func<ConsumerTVID, object>>>());
            var result = await _mediator.Send(query, cancellationToken);
            return result != null;
        }

        [HttpGet("GetDataBrokerDeletionStatuses")]
        public async Task<IActionResult> GetDataBrokerDeletionStatuses(Guid requestId, CancellationToken cancellationToken)
        {
            try
            {
                var allBrokersCount = await _mediator.Send(new GetAllDataBrokerCountQuery(requestId), cancellationToken);
                var countsByStatus = await _mediator.Send(new GetDataBrokerDeletionStatusCountQuery(requestId), cancellationToken);
                countsByStatus.TotalDataBrokers = allBrokersCount.TotalDataBrokers;

                await _messageBusService.PublishAsync(
                message: $"DropRequestStatusesSummaryFetched|RequestId:{requestId}|{_actor}",
                payload: countsByStatus,
                topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(countsByStatus);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetDropRequestStatuses failed: {ex.Message}");
                await _messageBusService.PublishAsync(
                    message: $"DropRequestStatusesSummaryError|RequestId:{requestId}|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }
        [HttpGet("GetConsumerByDropRequestId/{dropRequestId:guid}")]
        public async Task<IActionResult> GetConsumerByDropRequestId(Guid dropRequestId, CancellationToken cancellationToken)
        {
            try
            {
                // First, get the drop request to find the consumer GUID
                var dropRequestQuery = new GetEntityByIdQuery<DropRequest, DropRequestReadDto>(dropRequestId);
                var dropRequest = await _mediator.Send(dropRequestQuery, cancellationToken);

                if (dropRequest == null)
                {
                    await _messageBusService.PublishAsync(
                        message: $"DropRequestNotFound|{_actor}",
                        payload: new { DropRequestId = dropRequestId },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return NotFound(new { message = "Drop request not found" });
                }

                // Now get the consumer by consumer GUID
                var consumerQuery = new GetEntityByIdQuery<Domain.Entities.Consumer.Consumer, ConsumerReadDto>(dropRequest.ConsumerGuid);
                var consumer = await _mediator.Send(consumerQuery, cancellationToken);

                if (consumer == null)
                {
                    await _messageBusService.PublishAsync(
                        message: $"ConsumerNotFoundByDropRequestId|{_actor}",
                        payload: new { DropRequestId = dropRequestId, ConsumerGuid = dropRequest.ConsumerGuid },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return NotFound(new { message = "Consumer not found" });
                }

                await _messageBusService.PublishAsync(
                    message: $"ConsumerFetchedByDropRequestId|{_actor}",
                    payload: new { DropRequestId = dropRequestId, ConsumerGuid = consumer.Id },
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(consumer);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetConsumerByDropRequestId failed: {ex.Message}");
                await _messageBusService.PublishAsync(
                    message: $"GetConsumerByDropRequestIdError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while fetching consumer by drop request ID", error = ex.Message });
            }
        }
        [HttpGet("GetDropRequestInfo/{dropRequestId:guid}")]
        public async Task<IActionResult> GetDropRequestInfo(Guid dropRequestId, CancellationToken cancellationToken)
        {
            try
            {
                var dropRequestQuery = new GetEntityByIdQuery<DropRequest, DropRequestReadDto>(dropRequestId);
                var dropRequest = await _mediator.Send(dropRequestQuery, cancellationToken);

                if (dropRequest == null)
                {
                    await _messageBusService.PublishAsync(
                        message: $"DropRequestNotFound|{_actor}",
                        payload: new { DropRequestId = dropRequestId },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return NotFound(new { message = "Drop request not found" });
                }

                await _messageBusService.PublishAsync(
                    message: $"DropRequestInfoFetched|{_actor}",
                    payload: dropRequest,
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(dropRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetDropRequestInfo failed: {ex.Message}");
                await _messageBusService.PublishAsync(
                    message: $"GetDropRequestInfoError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while fetching drop request info", error = ex.Message });
            }
        }
       
        [HttpPost("CreateConsumerActivityLog")]
        public async Task<IActionResult> CreateConsumerActivityLog([FromBody] ConsumerActivityLogDto activityLogDto, CancellationToken cancellationToken)
        {
            try
            {
                if (activityLogDto == null)
                {
                    return BadRequest("Activity log data is required.");
                }

                var createCommand = new CreateEntityCommand<ConsumerActivityLog, ConsumerActivityLogDto, Guid>(activityLogDto);
                var result = await _mediator.Send(createCommand, cancellationToken);

                await _messageBusService.PublishAsync(
                    message: $"ConsumerActivityLogCreated|{_actor}",
                    payload: new { ActivityLogId = result, ConsumerGuid = activityLogDto.ConsumerGuid, DropRequestId = activityLogDto.DropRequestId },
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(new { message = "Consumer activity log created successfully", ActivityLogId = result });
            }
            catch (Exception ex)
            {
                _logger.LogError($"CreateConsumerActivityLog failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"CreateConsumerActivityLogError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );

                return StatusCode(500, new { message = "An error occurred while creating consumer activity log", error = ex.Message });
            }
        }
        [HttpGet("GetConsumerActivityLogs/{consumerGuid:guid}")]
        public async Task<IActionResult> GetConsumerActivityLogs(Guid consumerGuid, CancellationToken cancellationToken)
        {
            try
            {
                // Use ListEntitiesQuery to get all activity logs for the consumer
                var query = new ListEntitiesQuery<ConsumerActivityLog, ConsumerActivityLogDto>(
                    pageNumber: 1,
                    pageSize: 1000, // Get all logs
                    filters: new List<CPPA.SharedKernel.Filtering.FilterCondition>
                    {
                        new CPPA.SharedKernel.Filtering.FilterCondition
                        {
                            PropertyName = "ConsumerGuid",
                            Operator = CPPA.SharedKernel.Filtering.FilterOperator.Equals,
                            Value = consumerGuid
                        }
                    }
                );

                var result = await _mediator.Send(query, cancellationToken);

                if (result == null || !result.Items.Any())
                {
                    await _messageBusService.PublishAsync(
                        message: $"ConsumerActivityLogsNotFound|{_actor}",
                        payload: new { ConsumerGuid = consumerGuid },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return Ok(new List<ConsumerActivityLogDto>()); // Return empty list
                }

                await _messageBusService.PublishAsync(
                    message: $"ConsumerActivityLogsFetched|{_actor}",
                    payload: new { ConsumerGuid = consumerGuid, LogCount = result.Items.Count },
                    topicName: _azureServiceBusOptions.TopicName
                );


                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetConsumerActivityLogs failed: {ex.Message}");
                await _messageBusService.PublishAsync(
                    message: $"GetConsumerActivityLogsError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while fetching consumer activity logs", error = ex.Message });
            }
        }
        [HttpPost("CreateConsumerNote")]
        public async Task<IActionResult> CreateConsumerNote([FromBody] ConsumerNotesDto consumerNotesDto, CancellationToken cancellationToken)
        {
            try
            {
                if (consumerNotesDto == null)
                {
                    return BadRequest("Invalid consumer notes data.");
                }

                var createCommand = new CreateEntityCommand<ConsumerNotes, ConsumerNotesDto, Guid>(consumerNotesDto);
                var result = await _mediator.Send(createCommand, cancellationToken);

                await _messageBusService.PublishAsync(
                    message: $"ConsumerNoteCreated|{_actor}",
                    payload: new { ConsumerGuid = consumerNotesDto.ConsumerGuid, DropRequestId = consumerNotesDto.DropRequestId, NoteId = result },
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(new { message = "Consumer note created successfully", noteId = result });
            }
            catch (Exception ex)
            {
                _logger.LogError($"CreateConsumerNote failed: {ex.Message}");
                await _messageBusService.PublishAsync(
                    message: $"CreateConsumerNoteError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while creating consumer note", error = ex.Message });
            }
        }



        [HttpGet("GetConsumerNotesByDropRequest/{dropRequestId:guid}")]
        public async Task<IActionResult> GetConsumerNotesByDropRequest(Guid dropRequestId, CancellationToken cancellationToken)
        {
            try
            {
                var query = new ListEntitiesQuery<ConsumerNotes, ConsumerNotesDto>(
                    pageNumber: 1,
                    pageSize: 1000, // Get all notes
                    filters: new List<CPPA.SharedKernel.Filtering.FilterCondition>
                    {
                        new CPPA.SharedKernel.Filtering.FilterCondition
                        {
                            PropertyName = "DropRequestId",
                            Operator = CPPA.SharedKernel.Filtering.FilterOperator.Equals,
                            Value = dropRequestId
                        }
                    }
                );

                var result = await _mediator.Send(query, cancellationToken);

                if (result == null || !result.Items.Any())
                {
                    await _messageBusService.PublishAsync(
                        message: $"ConsumerNotesByDropRequestNotFound|{_actor}",
                        payload: new { DropRequestId = dropRequestId },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return Ok(new List<ConsumerNotesDto>()); // Return empty list
                }

                await _messageBusService.PublishAsync(
                    message: $"ConsumerNotesByDropRequestFetched|{_actor}",
                    payload: new { DropRequestId = dropRequestId, NotesCount = result.Items.Count },
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetConsumerNotesByDropRequest failed: {ex.Message}");
                await _messageBusService.PublishAsync(
                    message: $"GetConsumerNotesByDropRequestError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while fetching consumer notes by drop request", error = ex.Message });
            }
        }
        [HttpPut("UpdateDropRequestFeedback")]
        public async Task<IActionResult> UpdateDropRequestFeedback([FromBody] DropRequestFeedbackUpdateDto request, CancellationToken cancellationToken)
        {
            try
            {
                var command = new UpdateDropRequestFeedbackCommand(request);
                var result = await _mediator.Send(command, cancellationToken);

                if (result)
                {
                    await _messageBusService.PublishAsync(
                        message: $"DropRequestFeedbackUpdated|{_actor}",
                        payload: new
                        {
                            DropRequestId = request.Id,
                            Rating = request.Rating,
                            Feedback = request.Feedback,
                            IsNotify = request.IsNotify,
                            IsSubscribe = request.IsSubscribe,
                            IncludeFutureDB = request.IncludeFutureDB
                        },
                        topicName: _azureServiceBusOptions.TopicName
                    );

                    return Ok(new { message = "Drop request feedback updated successfully" });
                }

                return BadRequest(new { message = "Failed to update drop request feedback" });
            }
            catch (Exception ex)
            {
                _logger.LogError($"UpdateDropRequestFeedback failed: {ex.Message}");
                await _messageBusService.PublishAsync(
                    message: $"UpdateDropRequestFeedbackError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while updating drop request feedback", error = ex.Message });
            }
        }
    }

}
