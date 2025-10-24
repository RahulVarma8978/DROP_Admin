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

namespace CPPA.DROP.Consumer.API.Controllers
{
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

        [HttpPost("CreateConsumerDropRequest")]
        public async Task<IActionResult> CreateConsumerDropRequest([FromBody] ConsumerCreateDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var existingDropRequest = await GetActiveDropRequestWithin45Days(dto.Id, cancellationToken);

                if (existingDropRequest != null)
                {
                    if (existingDropRequest != null)
                    {
                        if (existingDropRequest.DropRequestStatusId != DropRequestStatusIds.WithDrawByConsumer)
                        {
                            var addedDate = existingDropRequest.CreatedAt.ToString("MM/dd/yyyy");
                            var processDate = existingDropRequest.CreatedAt.AddDays(45).ToString("MM/dd/yyyy");

                            await _messageBusService.PublishAsync(
                                message: $"DropRequestSubmitRejectedActiveExists|{_actor}",
                                payload: new { ConsumerGuid = dto.Id, ExistingRequestDate = addedDate, ProcessDate = processDate },
                                topicName: _azureServiceBusOptions.TopicName
                            );

                            return BadRequest($"Only one request can be processed every 45 days. Your updated request has been submitted and will be processed after: {processDate}");
                        }
                    }
                }


                if (dto.NewItems != null)
                {
                    await ProcessNewItemsOnly(dto.NewItems, cancellationToken);
                }

                var existingConsumer = await GetConsumerByGuid(dto.Id, cancellationToken);

                if (existingConsumer != null)
                {
                    // Process agent data for existing consumer
                    await ProcessAgentDataFromCreateDto(dto, cancellationToken);

                    var dropRequestCreateDto = new DropRequestCreateDto
                    {
                        DropRequestId = Guid.NewGuid(),
                        ConsumerGuid = dto.Id,
                        DropRequestStatusId = DropRequestStatusIds.PostedByConsumer,
                        SubmittedByAgent = dto.IsAuthorizedAgent
                    };

                    var createDropRequestCommand = new CreateEntityCommand<DropRequest, DropRequestCreateDto, Guid>(dropRequestCreateDto);
                    var consumerResult = await _mediator.Send(createDropRequestCommand, cancellationToken);

                    await _messageBusService.PublishAsync(
                        message: $"CreateDropRequest|{_actor}",
                        payload: new
                        {
                            DropRequestId = consumerResult,
                            ConsumerGuid = dto.Id,
                            SubmittedByAgent = dto.IsAuthorizedAgent,
                            HasAgentData = dto.Agents != null
                        },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return Ok(consumerResult);
                }
                else
                {
                    // Create new consumer (agent data is included in the ConsumerCreateDto)
                    var createConsumerCommand = new CreateEntityCommand<Domain.Entities.Consumer.Consumer, ConsumerCreateDto, Guid>(dto);
                    var consumerResult = await _mediator.Send(createConsumerCommand, cancellationToken);

                    // Process agent data after consumer is created
                    if (dto.IsAuthorizedAgent && dto.Agents != null)
                    {
                        await ProcessAgentDataFromCreateDto(dto, cancellationToken);
                    }

                    await _messageBusService.PublishAsync(
                        message: $"CreateConsumerDropRequest|{_actor}",
                        payload: new
                        {
                            ConsumerGuid = consumerResult,
                            SubmittedByAgent = dto.IsAuthorizedAgent,
                            HasAgentData = dto.Agents != null
                        },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return Ok(consumerResult);
                }
            }

            catch (Exception ex)
            {
                _logger.LogError($"Consumer Create failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"CreateConsumerDropRequestError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while creating drop request", error = ex.Message });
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
                    payload: result,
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


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                var query = new GetEntityByIdQuery<Domain.Entities.Consumer.Consumer, ConsumerReadDto>(id
                    );

                var result = await _mediator.Send(query, cancellationToken);
                HashConsumerData(result);
                await _messageBusService.PublishAsync(
                    message: $"ConsumerFetchedById|{_actor}",
                    payload: result,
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

        private void HashConsumerData(ConsumerReadDto consumer)
        {
            if (consumer == null) return;

            HashCollection(consumer.Emails, e => e.Email, (e, value) => e.Email = value);
            HashCollection(consumer.Phones, p => p.PhoneNumber, (p, value) => p.PhoneNumber = value);
            HashCollection(consumer.Devices, d => d.DeviceIdentifier, (d, value) => d.DeviceIdentifier = value);
            HashCollection(consumer.MAIDs, d => d.MAID, (d, value) => d.MAID = value);
            HashCollection(consumer.TVIDs, d => d.TVID, (d, value) => d.TVID = value);
            HashCollection(consumer.VINs, d => d.VIN, (d, value) => d.VIN = value);
            HashCollection(consumer.Names, n => n.FirstName, (n, value) => n.FirstName = value);
            HashCollection(consumer.Names, n => n.LastName, (n, value) => n.LastName = value);
            HashCollection(consumer.Names, n => n.MiddleName, (n, value) => n.MiddleName = value);
            HashCollection(consumer.Names, n => n.Suffix, (n, value) => n.Suffix = value);
            HashCollection(consumer.ZipCodes, z => z.ZipCode, (z, value) => z.ZipCode = value);
        }

        private void HashCollection<T>(List<T> collection, Func<T, string> getter, Action<T, string> setter)
        {
            if (collection == null) return;

            foreach (var item in collection)
            {
                var value = getter(item);
                if (!string.IsNullOrEmpty(value))
                {
                    setter(item, HashFilterService.ComputeHashFilter(value));
                }
            }
        }

        [HttpGet("GetAllDataBrokers")]
        public async Task<IActionResult> GetAllDataBrokers(Guid requestId, CancellationToken cancellationToken)
        {
            try
            {
                var query = new GetAllDataBrokersQuery(requestId);
                var result = await _mediator.Send(query, cancellationToken);
                await _messageBusService.PublishAsync(
                message: $"AllDataBrokersFetched|RequestId:{requestId}|{_actor}",
                payload: result,
                topicName: _azureServiceBusOptions.TopicName
                );
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Get All DataBrokers failed: {ex.Message}");

                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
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
        [HttpGet("GetDropRequestByConsumerGuid")]
        public async Task<IActionResult> GetDropRequestByConsumerGuid([FromQuery] Guid consumerGuid, CancellationToken cancellationToken)
        {
            try
            {
                // Use ListEntitiesQuery to get all drop requests for the consumer
                var query = new ListEntitiesQuery<DropRequest, DropRequestReadDto>(
                    pageNumber: 1,
                    pageSize: 100, // Get all drop requests for the consumer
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

                // Get the most recent drop request (latest CreatedAt)
                var mostRecentDropRequest = result.Items.OrderByDescending(dr => dr.CreatedAt).First();

                // Also include the total count of drop requests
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
        [HttpGet("GetDropRequestSummary")]
        public async Task<IActionResult> GetDropRequestSummary([FromQuery] Guid consumerGuid, CancellationToken cancellationToken)
        {
            try
            {
                var query = new GetDropRequestSummaryQuery(consumerGuid);
                var result = await _mediator.Send(query, cancellationToken);

                if (result == null)
                {
                    await _messageBusService.PublishAsync(
                        message: $"DropRequestSummaryNotFound|{_actor}",
                        payload: new { ConsumerGuid = consumerGuid },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return NotFound(new { message = "No DropRequest found for the given ConsumerGuid" });
                }

                await _messageBusService.PublishAsync(
                    message: $"DropRequestSummaryFetched|{_actor}",
                    payload: result,
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetDropRequestSummary failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"DropRequestSummaryFetchedError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while fetching drop request summary", error = ex.Message });
            }
        }
        //Comment this method and combine the PostDropRequest with createConsumerDropRequest method
        //[HttpPost("DropRequest")]
        //public async Task<IActionResult> PostDropRequest([FromBody] DropRequestSubmitDto requestDto, CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        // Check if a drop request is present within the 45 day period
        //        var existingDropRequest = await GetActiveDropRequestWithin45Days(requestDto.ConsumerGuid, cancellationToken);

        //        if (existingDropRequest != null)
        //        {
        //            if (existingDropRequest.DropRequestStatusId != DropRequestStatusIds.WithDrawByConsumer)
        //            {
        //                var addedDate = existingDropRequest.CreatedAt.ToString("MM/dd/yyyy");

        //                await _messageBusService.PublishAsync(
        //                    message: $"DropRequestSubmitRejectedActiveExists|{_actor}",
        //                    payload: new { ConsumerGuid = requestDto.ConsumerGuid, ExistingRequestDate = addedDate },
        //                    topicName: _azureServiceBusOptions.TopicName
        //                );

        //                return BadRequest($"You have submitted a drop request on {addedDate}. Next drop request can be submitted after  45 days.");
        //            }
        //            else
        //            {

        //                var updateDto = new DropRequestUpdateDto
        //                {
        //                    Id = existingDropRequest.Id,
        //                    ConsumerGuid = requestDto.ConsumerGuid,
        //                    DropRequestStatusId = DropRequestStatusIds.PostedByConsumer
        //                };

        //                var updateCommand = new UpdateEntityCommand<DropRequest, DropRequestUpdateDto>(updateDto);
        //                await _mediator.Send(updateCommand, cancellationToken);

        //                await _messageBusService.PublishAsync(
        //                    message: $"DropRequestReactivated|{_actor}",
        //                    payload: new { RequestId = existingDropRequest.Id, ConsumerGuid = requestDto.ConsumerGuid },
        //                    topicName: _azureServiceBusOptions.TopicName
        //                );

        //                return Ok(new { message = "Your deletion request has been reactivated", RequestId = existingDropRequest.Id });
        //            }
        //        }
        //        else
        //        {
        //            // Create new drop request
        //            var createDto = new DropRequestCreateDto
        //            {
        //                Id = Guid.NewGuid(),
        //                ConsumerGuid = requestDto.ConsumerGuid,
        //                DropRequestStatusId = DropRequestStatusIds.PostedByConsumer,
        //                SubmittedByAgent = requestDto.IsAuthorizedAgent
        //            };

        //            var createCommand = new CreateEntityCommand<DropRequest, DropRequestCreateDto, Guid>(createDto);
        //            var result = await _mediator.Send(createCommand, cancellationToken);

        //            await _messageBusService.PublishAsync(
        //                message: $"DropRequestCreated|{_actor}",
        //                payload: new { RequestId = result, ConsumerGuid = requestDto.ConsumerGuid, SubmittedByAgent = requestDto.IsAuthorizedAgent },
        //                topicName: _azureServiceBusOptions.TopicName
        //            );

        //            return Ok(new { message = "Your deletion request has been submitted", RequestId = result });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"PostDropRequest failed: {ex.Message}");

        //        await _messageBusService.PublishAsync(
        //            message: $"DropRequestSubmitError|{_actor}",
        //            payload: ex.Message,
        //            topicName: _azureServiceBusOptions.TopicName
        //        );
        //        return StatusCode(500, new { message = "An error occurred while processing drop request", error = ex.Message });
        //    }
        //}


        //[HttpPut("CancelDropRequest")]
        //public async Task<IActionResult> CancelDropRequest([FromBody] DropRequestUpdateDto requestDto, CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        // Get the active drop request within 45 days

        //        var existingDropRequest = await GetActiveDropRequestWithin45Days(requestDto.ConsumerGuid, cancellationToken);

        //        if (existingDropRequest == null)
        //        {
        //            await _messageBusService.PublishAsync(
        //                message: $"DropRequestUpdateNotFound|{_actor}",
        //                payload: new { ConsumerGuid = requestDto.ConsumerGuid },
        //                topicName: _azureServiceBusOptions.TopicName
        //            );
        //            return BadRequest("A drop request submitted within 45 days was not found");
        //        }

        //        // Check if request was accessed by data broker
        //        if (existingDropRequest.DropRequestStatusId == DropRequestStatusIds.PulledByDataBroker ||
        //            existingDropRequest.DropRequestStatusId == DropRequestStatusIds.AcknowledgedByDataBroker ||
        //            existingDropRequest.DropRequestStatusId == DropRequestStatusIds.CompletedByDataBroker)
        //        {
        //            await _messageBusService.PublishAsync(
        //                message: $"DropRequestUpdateAccessedByBroker|{_actor}",
        //                payload: new { ConsumerGuid = requestDto.ConsumerGuid, CurrentStatus = existingDropRequest.DropRequestStatusId },
        //                topicName: _azureServiceBusOptions.TopicName
        //            );
        //            return BadRequest("Drop request has already been accessed by a data broker");
        //        }

        //        // Update the status
        //var updateDto = new DropRequestUpdateDto
        //{
        //    Id = existingDropRequest.Id,
        //    ConsumerGuid = requestDto.ConsumerGuid,
        //    DropRequestStatusId = requestDto.WithdrawRequest
        //        ? DropRequestStatusIds.WithDrawByConsumer
        //        : DropRequestStatusIds.PostedByConsumer
        //};

        ////var updateCommand = new UpdateEntityCommand<DropRequest, DropRequestUpdateDto>(updateDto);
        //var updateCommand = new UpdateEntityCommand<DropRequest, DropRequestUpdateDto>(updateDto);
        //await _mediator.Send(updateCommand, cancellationToken);

        //        var message = requestDto.WithdrawRequest
        //            ? "Your deletion request has been withdrawn"
        //            : "Your deletion request has been reactivated";

        //        var getUpdatedQuery = new GetEntityByIdQuery<DropRequest, DropRequestReadDto>(existingDropRequest.Id);
        //        var updatedDropRequest = await _mediator.Send(getUpdatedQuery, cancellationToken);

        //        await _messageBusService.PublishAsync<DropRequestReadDto, DropRequestReadDto>(
        //            messageType: $"DropRequestUpdated|{_actor}",
        //            oldPayload: existingDropRequest,
        //            newPayload: updatedDropRequest,
        //            topicName: _azureServiceBusOptions.TopicName
        //        );

        //        return Ok(new { message = message });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"PutDropRequest failed: {ex.Message}");

        //        await _messageBusService.PublishAsync(
        //            message: $"DropRequestUpdateError|{_actor}",
        //            payload: ex.Message,
        //            topicName: _azureServiceBusOptions.TopicName
        //        );
        //        return StatusCode(500, new { message = "An error occurred while updating drop request", error = ex.Message });
        //    }
        //}

        [HttpPut("CancelDropRequest")]
        public async Task<IActionResult> CancelDropRequest([FromBody] DropRequestUpdateDto requestDto, CancellationToken cancellationToken)
        {
            try
            {
                // Get the active drop request within 45 days
                //var existingDropRequest = await GetActiveDropRequestWithin45Days(requestDto.ConsumerGuid, cancellationToken);
                var existingDropRequest = await GetDropRequestById(requestDto.Id, cancellationToken);
                if (existingDropRequest == null)
                {
                    await _messageBusService.PublishAsync(
                        message: $"DropRequestNotFound|{_actor}",
                        payload: new { DropRequestId = requestDto.Id },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return BadRequest("No data found");
                }

                if (existingDropRequest.DropRequestStatusId == DropRequestStatusIds.WithDrawByConsumer)
                {
                    await _messageBusService.PublishAsync(
                        message: $"NoActiveDropRequestToCancel|{_actor}",
                        payload: new { DropRequestId = requestDto.Id, CurrentStatus = existingDropRequest.DropRequestStatusId },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return BadRequest("No active drop request to cancel");
                }

                // Check if request was accessed by data broker
                if (existingDropRequest.DropRequestStatusId == DropRequestStatusIds.PulledByDataBroker ||
                    existingDropRequest.DropRequestStatusId == DropRequestStatusIds.AcknowledgedByDataBroker ||
                    existingDropRequest.DropRequestStatusId == DropRequestStatusIds.CompletedByDataBroker)
                {
                    await _messageBusService.PublishAsync(
                        message: $"DropRequestUpdateAccessedByBroker|{_actor}",
                        payload: new { DropRequestId = requestDto.Id, CurrentStatus = existingDropRequest.DropRequestStatusId },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return BadRequest("Drop request has already been accessed by a data broker");
                }

                // Use tracked update via foreign key: ConsumerGuid
                var updateDto = new DropRequestUpdateDto
                {
                    Id = requestDto.Id,
                    DropRequestStatusId = DropRequestStatusIds.WithDrawByConsumer

                };

                var updateCommand = new UpdateEntityCommandTracking<DropRequest, DropRequestUpdateDto>(
                    updateDto,
                    lookupPropertyName: nameof(DropRequest.Id),
                    lookupValue: requestDto.Id
                );
                await _mediator.Send(updateCommand, cancellationToken);

                var message = "Your deletion request has been withdrawn";

                // Re-fetch the updated entity to ensure latest state
                var getUpdatedQuery = new GetEntityByIdQuery<DropRequest, DropRequestReadDto>(existingDropRequest.Id);
                var updatedDropRequest = await _mediator.Send(getUpdatedQuery, cancellationToken);

                await _messageBusService.PublishAsync<DropRequestReadDto, DropRequestReadDto>(
                    messageType: $"DropRequestUpdated|{_actor}",
                    oldPayload: existingDropRequest,
                    newPayload: updatedDropRequest,
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(new { message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"PutDropRequest failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"DropRequestUpdateError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );

                return StatusCode(500, new { message = "An error occurred while updating drop request", error = ex.Message });
            }
        }
        private async Task<DropRequestReadDto?> GetDropRequestById(Guid dropRequestId, CancellationToken cancellationToken)
        {
            DropRequestReadDto result = null;
            try
            {
                var query = new GetEntityByIdQuery<Domain.Entities.CpaaAdmin.DropRequest, DropRequestReadDto>(dropRequestId);

                result = await _mediator.Send(query, cancellationToken);

                await _messageBusService.PublishAsync(
                    message: $"DropRequestById|{_actor}",
                    payload: result,
                    topicName: _azureServiceBusOptions.TopicName
                );
            }
            catch (Exception ex)
            {
                _logger.LogError($"DropRequest Get failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"DropRequestByIdError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
            }
            return result;
        }
        private async Task<DropRequestReadDto?> GetActiveDropRequestWithin45Days(Guid consumerGuid, CancellationToken cancellationToken)
        {
            // Get all drop requests for the consumer within the last 45 days
            var query = new ListEntitiesQuery<DropRequest, DropRequestReadDto>(
                pageNumber: 1,
                pageSize: 100, // Get all drop requests for the consumer
                filters: new List<CPPA.SharedKernel.Filtering.FilterCondition>
                {
                    new CPPA.SharedKernel.Filtering.FilterCondition
                    {
                        PropertyName = "ConsumerGuid",
                        Operator = CPPA.SharedKernel.Filtering.FilterOperator.Equals,
                        Value = consumerGuid
                    },
                    new CPPA.SharedKernel.Filtering.FilterCondition
                    {
                        PropertyName = "CreatedAt",
                        Operator = CPPA.SharedKernel.Filtering.FilterOperator.GreaterThanOrEqual,
                        Value = DateTime.Now.AddDays(-45)
                    }
                },
                dr => dr.Status,
                dr => dr.Status.StatusType,
                dr => dr.DropRequestStatuses
            );

            var result = await _mediator.Send(query, cancellationToken);

            // Return the most recent active drop request (excluding withdrawn requests)
            if (result != null && result.Items.Any())
            {
                var activeRequests = result.Items
                    .Where(dr => dr.DropRequestStatusId != DropRequestStatusIds.WithDrawByConsumer)
                    .OrderByDescending(dr => dr.CreatedAt)
                    .ToList();

                return activeRequests.FirstOrDefault();
            }

            return null;
        }
        //rename this to PostConsumerProfile and call this in save button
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
                        payload: "Consumer profile submission failed: all fields (ZipCodes, PhoneNumbers, EmailAddresses, DeviceIdentifiers, Names, Agents) are empty.",
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return BadRequest(new { message = "Consumer profile submission failed: all fields are empty." });
                }

                // Process only new items (without DbId) to avoid duplicates, including agent data
                await ProcessNewItemsOnly(consumerIdentityForm, cancellationToken);

                // Process agent data if present
                await ProcessAgentData(consumerIdentityForm, cancellationToken);

                var payload = new Dictionary<string, object>
                {
                    { "ConsumerGuid", consumerIdentityForm.ConsumerGuid }
                };

                var newNamesCount = consumerIdentityForm.Names?.Count(n => n.DbId != null) ?? 0;
                if (newNamesCount >= 1)
                {
                    payload.Add("NewNamesCount", newNamesCount);
                }

                var newEmailsCount = consumerIdentityForm.EmailAddresses?.Count(e => e.DbId != null) ?? 0;
                if (newEmailsCount >= 1)
                {
                    payload.Add("NewEmailsCount", newEmailsCount);
                }

                var newPhonesCount = consumerIdentityForm.PhoneNumbers?.Count(p => p.DbId != null) ?? 0;
                if (newPhonesCount >= 1)
                {
                    payload.Add("NewPhonesCount", newPhonesCount);
                }

                var newZipCodesCount = consumerIdentityForm.ZipCodes?.Count(z => z.DbId != null) ?? 0;
                if (newZipCodesCount >= 1)
                {
                    payload.Add("NewZipCodesCount", newZipCodesCount);
                }

                var newDevicesCount = consumerIdentityForm.DeviceIdentifiers?.Count(d => d.DbId != null) ?? 0;
                if (newDevicesCount >= 1)
                {
                    payload.Add("NewDevicesCount", newDevicesCount);
                }
                var newMAIDsCount = consumerIdentityForm.MAIDs?.Count(m => m.DbId != null) ?? 0;
                if (newMAIDsCount >= 1)
                {
                    payload.Add("NewMAIDsCount", newMAIDsCount);
                }
                var newTVIDsCount = consumerIdentityForm.TVIDs?.Count(t => t.DbId != null) ?? 0;
                if (newTVIDsCount >= 1)
                {
                    payload.Add("NewTVIDsCount", newTVIDsCount);
                }
                var newVINsCount = consumerIdentityForm.VINs?.Count(v => v.DbId != null) ?? 0;
                if (newVINsCount >= 1)
                {
                    payload.Add("NewVINsCount", newVINsCount);
                }

                if (consumerIdentityForm.AuthorizedAgent && consumerIdentityForm.Agents != null)
                {
                    payload.Add("AuthorizedAgent", true);
                    payload.Add("AgentFirstName", consumerIdentityForm.Agents.FirstName);
                    payload.Add("AgentLastName", consumerIdentityForm.Agents.LastName);
                    payload.Add("AgentEmail", consumerIdentityForm.Agents.Email);
                }

                await _messageBusService.PublishAsync(
                    message: $"DropRequestConsumerInfoUpdated|{_actor}",
                    payload: payload,
                    topicName: _azureServiceBusOptions.TopicName
                );

                // Return the updated ConsumerIdentityFormDto with DbIds populated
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
        private async Task<ConsumerReadDto?> GetConsumerByGuid(Guid consumerGuid, CancellationToken cancellationToken)
        {
            var predicates = new List<Expression<Func<Domain.Entities.Consumer.Consumer, bool>>>
            {
                c => c.Id == consumerGuid
            };

            var query = new GenericQueryList<Domain.Entities.Consumer.Consumer, ConsumerReadDto>(predicates, new List<Expression<Func<Domain.Entities.Consumer.Consumer, object>>>());
            var result = await _mediator.Send(query, cancellationToken);

            return result;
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
                        nameDto.DbId = newId; // Set the DbId for the created item
                    }
                }

            }

            if (consumerIdentityForm.EmailAddresses?.Count > 0)
            {
                // Process only new Emails (without DbId)
                var newEmails = consumerIdentityForm.EmailAddresses.Where(e => e.DbId == null).ToList();
                if (newEmails != null && newEmails.Count != 0)
                {
                    foreach (var emailDto in newEmails)
                    {
                        if (await IsDuplicateEmail(consumerIdentityForm.ConsumerGuid, emailDto, cancellationToken))
                        {
                            continue; // Skip duplicates
                        }
                        emailDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var createCommand = new CreateEntityCommand<ConsumerEmail, ConsumerEmailDto, Guid>(emailDto);
                        var newId = await _mediator.Send(createCommand, cancellationToken);
                        emailDto.DbId = newId; // Set the DbId for the created item
                    }
                }
            }

            // Process only new Phone Numbers (without DbId)
            if (consumerIdentityForm.PhoneNumbers?.Count > 0)
            {
                var newPhones = consumerIdentityForm.PhoneNumbers.Where(p => p.DbId == null).ToList();
                if (newPhones != null && newPhones.Count != 0)
                {
                    foreach (var phoneDto in newPhones)
                    {
                        if (await IsDuplicatePhone(consumerIdentityForm.ConsumerGuid, phoneDto, cancellationToken))
                        {
                            continue; // Skip duplicates
                        }

                        phoneDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var createCommand = new CreateEntityCommand<ConsumerPhone, ConsumerPhoneDto, Guid>(phoneDto);
                        var newId = await _mediator.Send(createCommand, cancellationToken);
                        phoneDto.DbId = newId; // Set the DbId for the created item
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
                            continue; // Skip duplicates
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
                            continue; // Skip duplicates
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
                            continue; // Skip duplicates
                        }
                        maidDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var createCommand = new CreateEntityCommand<ConsumerMAID, ConsumerMAIDDto, Guid>(maidDto);
                        var newId = await _mediator.Send(createCommand, cancellationToken);
                        maidDto.DbId = newId; // Set the DbId for the created item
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
                            continue; // Skip duplicates
                        }
                        tvidDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var createCommand = new CreateEntityCommand<ConsumerTVID, ConsumerTVIDDto, Guid>(tvidDto);
                        var newId = await _mediator.Send(createCommand, cancellationToken);
                        tvidDto.DbId = newId; // Set the DbId for the created item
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
                            continue; // Skip duplicates
                        }
                        vinDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var createCommand = new CreateEntityCommand<ConsumerVIN, ConsumerVINDto, Guid>(vinDto);
                        var newId = await _mediator.Send(createCommand, cancellationToken);
                        vinDto.DbId = newId; // Set the DbId for the created item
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

        private async Task ProcessAgentData(ConsumerIdentityFormDto consumerIdentityForm, CancellationToken cancellationToken)
        {
            if (consumerIdentityForm.AuthorizedAgent && consumerIdentityForm.Agents != null)
            {
                // Create or update agent with IsActive = true
                var updateAgentCommand = new UpdateConsumerAgentCommand(
                    consumerIdentityForm.ConsumerGuid,
                    consumerIdentityForm.Agents,
                    true
                );

                await _mediator.Send(updateAgentCommand, cancellationToken);
            }
            else
            {
                // Deactivate agent (set IsActive = false) if checkbox is unchecked
                var deactivateAgentCommand = new UpdateConsumerAgentCommand(
                    consumerIdentityForm.ConsumerGuid,
                    consumerIdentityForm.Agents ?? new ConsumerAgentDto(), // Empty DTO for deactivation
                    false
                );

                await _mediator.Send(deactivateAgentCommand, cancellationToken);
            }
        }
        private async Task ProcessAgentDataFromCreateDto(ConsumerCreateDto dto, CancellationToken cancellationToken)
        {
            if (dto.IsAuthorizedAgent && dto.Agents != null)
            {
                // Create or update agent with IsActive = true
                var updateAgentCommand = new UpdateConsumerAgentCommand(
                    dto.Id,
                    dto.Agents,
                    true
                );

                await _mediator.Send(updateAgentCommand, cancellationToken);
            }
            else
            {
                // Deactivate agent (set IsActive = false) if checkbox is unchecked
                // Use empty DTO since we only need to set IsActive = false
                var deactivateAgentCommand = new UpdateConsumerAgentCommand(
                    dto.Id,
                    new ConsumerAgentDto
                    {
                        FirstName = string.Empty,
                        LastName = string.Empty,
                        Email = string.Empty,
                        BusinessName = string.Empty
                    }, // Empty DTO for deactivation
                    false
                );
                await _mediator.Send(deactivateAgentCommand, cancellationToken);
            }
        }
        [HttpGet("DataBrokerStatus/{dropRequestId:guid}")]
        public async Task<IActionResult> GetDataBrokerStatus(Guid dropRequestId, CancellationToken cancellationToken)
        {
            try
            {
                var predicates = new List<Expression<Func<DropRequestStatus, bool>>>
                {
                    drs => drs.DropRequestId == dropRequestId
                };

                var includes = new List<Expression<Func<DropRequestStatus, object>>>
                {
                    drs => drs.DataBroker,
                    drs => drs.Status,
                    drs => drs.DropRequest
                };

                var query = new GenericQueryList<DropRequestStatus, DropRequestStatusDto>(predicates, includes);
                var result = await _mediator.Send(query, cancellationToken);

                if (result == null)
                {
                    await _messageBusService.PublishAsync(
                        message: $"DataBrokerStatusNotFound|{_actor}",
                        payload: new { DropRequestId = dropRequestId },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return NotFound(new { message = "No DataBroker status found for the given DropRequestId" });
                }

                await _messageBusService.PublishAsync(
                    message: $"DataBrokerStatusFetched|{_actor}",
                    payload: result,
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetDataBrokerStatus failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"DataBrokerStatusFetchedError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while fetching data broker status", error = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpPost("CreateComplaint")]
        public async Task<IActionResult> CreateComplaint(ComplaintDto complaintDto, CancellationToken cancellationToken)
        {
            try
            {
                if (complaintDto == null)
                {
                    return BadRequest("Complaint data is required.");
                }

                var response = await _zendeskService.CreateTicketAsync(new CPPA.SharedKernel.DTOs.Zendesk.ContactFormModel
                {
                    FirstName = complaintDto.ContactFirstName,
                    Email = complaintDto.ContactEmail,
                    LastName = complaintDto.ContactLastName,
                    Message = complaintDto.AdditionalInformation,
                    MiddleName = complaintDto.ContactMiddleName,
                    Reason = GetComplaintReasonText(complaintDto.ContactReasonId),
                    Phone = complaintDto.ContactPhoneNumber,
                    Suffix = complaintDto.ContactSuffix,
                    IsAppealFlow = false,
                    Subtype=complaintDto.Category,
                    SourceOfOrigination = "Consumer"
                }, cancellationToken);

                if (response.Success)
                {
                    complaintDto.ZendeskTicketID = response.Message;
                }

                var createCommand = new CreateEntityCommand<Complaint, ComplaintDto, Guid>(complaintDto);
                var result = await _mediator.Send(createCommand, cancellationToken);
                await _messageBusService.PublishAsync(
                    message: $"ComplaintCreated|{_actor}",
                    payload: new { ComplaintId = result, ConsumerGuid = complaintDto.ConsumerGuId },
                    topicName: _azureServiceBusOptions.TopicName
                );
                return Ok(new { message = "Complaint created successfully", ComplaintId = result });
            }
            catch (Exception ex)
            {
                _logger.LogError($"CreateComplaint failed: {ex.Message}");
                await _messageBusService.PublishAsync(
                    message: $"CreateComplaintError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while creating complaint", error = ex.Message });
            }
        }

        private string GetComplaintReasonText(Guid? reasonId)
        {
            if (!reasonId.HasValue)
                return "Other";

            return reasonId.Value switch
            {
                var id when id == ComplaintReasonIds.Issueswithidentityverification => "Issues with identity verification",
                var id when id == ComplaintReasonIds.Requestreviewofresidencydetermination => "Request review of residency determination",
                var id when id == ComplaintReasonIds.Databrokerdidnotdeletemydata => "Data broker did not delete my data",
                var id when id == ComplaintReasonIds.Issueswithrequest => "Issues with request",
                var id when id == ComplaintReasonIds.Issueswithmydataprofile => "Issues with my data profile",
                var id when id == ComplaintReasonIds.Feedbackandsuggestions => "Feedback and suggestions",
                var id when id == ComplaintReasonIds.Other => "Other",
                _ => "Other"
            };
        }

        [HttpGet("GetComplaintsByConsumerGuid")]
        public async Task<IActionResult> GetComplaintsByConsumerGuid([FromQuery] Guid consumerGuid, CancellationToken cancellationToken)
        {
            try
            {
                // Use GenericQuery to find the complaint by ConsumerGuId and map it to DTO
                var query = new GenericQuery<Complaint, ComplaintDto>(consumerGuid, "ConsumerGuId", "Status,ContactReasonLookup");
                var result = await _mediator.Send(query, cancellationToken);

                if (result == null)
                {
                    await _messageBusService.PublishAsync(
                        message: $"ComplaintsNotFound|{_actor}",
                        payload: new { ConsumerGuid = consumerGuid },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return NotFound(new { message = "No complaints found for the given ConsumerGuid" });
                }

                await _messageBusService.PublishAsync(
                    message: $"ComplaintsFetched|{_actor}",
                    payload: result,
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetComplaintsByConsumerGuid failed: {ex.Message}");
                await _messageBusService.PublishAsync(
                    message: $"GetComplaintsByConsumerGuidError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while fetching complaints", error = ex.Message });
            }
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

        [AllowAnonymous]
        [HttpGet("GetDropRequestInfo/{dropRequestId:guid}")]
        public async Task<IActionResult> GetDropRequestInfo(Guid dropRequestId, CancellationToken cancellationToken)
        {
            try
            {
                var result = await GetDropRequestById(dropRequestId, cancellationToken);

                if (result == null)
                {
                    await _messageBusService.PublishAsync(
                        message: $"DropRequestInfoNotFound|{_actor}",
                        payload: new { DropRequestId = dropRequestId },
                        topicName: _azureServiceBusOptions.TopicName
                    );
                    return NotFound(new { message = "No DROP request found for the given ID" });
                }

                await _messageBusService.PublishAsync(
                    message: $"DropRequestInfoFetched|{_actor}",
                    payload: result,
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetDropRequestInfo failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"DropRequestInfoFetchedError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return StatusCode(500, new { message = "An error occurred while fetching drop request info", error = ex.Message });
            }
        }
        [HttpPost("CreateSubscriptionEmail")]
        public async Task<IActionResult> CreateSubscriptionEmail([FromBody] SubscriptionemailDTO subscriptionEmailDto, CancellationToken cancellationToken)
        {
            try
            {
                if (subscriptionEmailDto == null)
                {
                    return BadRequest("Subscription email data is required.");
                }

                if (string.IsNullOrWhiteSpace(subscriptionEmailDto.EmailAddress))
                {
                    return BadRequest("Email address is required.");
                }

                var saveCommand = new SaveSubscriptionEmailCommand(subscriptionEmailDto);
                var result = await _mediator.Send(saveCommand, cancellationToken);

                await _messageBusService.PublishAsync(
                    message: $"SubscriptionEmailCreated|{_actor}",
                    payload: new { SubscriptionEmailId = result, EmailAddress = subscriptionEmailDto.EmailAddress },
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(new { message = "Subscription email saved successfully", SubscriptionEmailId = result });
            }
            catch (Exception ex)
            {
                _logger.LogError($"CreateSubscriptionEmail failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"CreateSubscriptionEmailError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );

                return StatusCode(500, new { message = "An error occurred while saving subscription email", error = ex.Message });
            }
        }
        [HttpPut("SyncComplaintStatusWithZendesk")]
        public async Task<IActionResult> SyncComplaintStatusWithZendesk([FromQuery] Guid complaintId, CancellationToken cancellationToken)
        {
            try
            {
                // Get the complaint
                var query = new GetEntityByIdQuery<Complaint, ComplaintDto>(complaintId);
                var complaint = await _mediator.Send(query, cancellationToken);

                if (complaint == null)
                {
                    return NotFound(new { message = "Complaint not found" });
                }

                // Only check Zendesk if complaint is still pending approval
                if (complaint.StatusId != ComplaintStatusIds.PendingApproval)
                {
                    return Ok(new { message = "Complaint status already resolved", currentStatus = complaint.StatusId });
                }

                if (string.IsNullOrEmpty(complaint.ZendeskTicketID))
                {
                    return BadRequest(new { message = "No Zendesk ticket ID found for this complaint" });
                }

                // Get ticket status from Zendesk
                var zendeskResult = await _zendeskService.GetTicketStatusAsync(complaint.ZendeskTicketID, cancellationToken);

                if (!zendeskResult.Success)
                {
                    // Check if it's a non-appeal status (which we should ignore)
                    if (zendeskResult.Error?.Contains("non-appeal status") == true)
                    {
                        _logger.LogInformation("Ticket {TicketId} has non-appeal status, ignoring", complaint.ZendeskTicketID);
                        return Ok(new { message = "Ticket has non-appeal status, no update needed", ticketId = complaint.ZendeskTicketID });
                    }

                    _logger.LogError("Failed to get Zendesk ticket status: {Error}", zendeskResult.Error);
                    return StatusCode(500, new { message = "Failed to retrieve ticket status from Zendesk", error = zendeskResult.Error });
                }

                // Map Zendesk appeal status to complaint status
                Guid newStatusId;
                switch (zendeskResult.Data)
                {
                    case ZendeskAppealStatus.AppealApproved:
                        newStatusId = ComplaintStatusIds.Approved;
                        break;
                    case ZendeskAppealStatus.AppealRejected:
                        newStatusId = ComplaintStatusIds.Rejected;
                        break;
                    default:
                        // This should never happen with only two enum values
                        return StatusCode(500, new { message = "Invalid appeal status received from Zendesk", zendeskStatus = zendeskResult.Data.ToString() });
                }

                // Update complaint status
                var updateCommand = new UpdateComplaintStatusCommand(complaintId, newStatusId);
                var updateResult = await _mediator.Send(updateCommand, cancellationToken);

                if (!updateResult)
                {
                    return StatusCode(500, new { message = "Failed to update complaint status" });
                }

                await _messageBusService.PublishAsync(
                    message: $"ComplaintStatusSyncedWithZendesk|{_actor}",
                    payload: new { ComplaintId = complaintId, OldStatus = ComplaintStatusIds.PendingApproval, NewStatus = newStatusId, ZendeskStatus = zendeskResult.Data.ToString() },
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(new
                {
                    message = "Complaint status updated successfully",
                    newStatus = newStatusId,
                    zendeskStatus = zendeskResult.Data.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"SyncComplaintStatusWithZendesk failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"SyncComplaintStatusWithZendeskError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName
                );

                return StatusCode(500, new { message = "An error occurred while syncing complaint status", error = ex.Message });
            }
        }
        [AllowAnonymous]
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
    }
}