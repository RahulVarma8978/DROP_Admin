using CPPA.Application.Common.CQRS;
using CPPA.Application.Common.CQRS.Consumer;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.DTOs.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using CPPA.Infrastructure.Messaging;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using System.Linq;
using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;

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

        public ConsumerController(
            IMediator mediator,
            IMessageBusService messageBusService,
            IOptions<AzureServiceBusOptions> azureServiceBusOptions,
            ILogger<ConsumerController> logger,
            ICurrentUserService currentUserService
        )
         {
            _mediator = mediator;
            _messageBusService = messageBusService;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _logger = logger;
            _actor = $"{currentUserService?.UserId}:{currentUserService?.UserName}";
        }

        [HttpPost("CreateConsumer")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateConsumer([FromBody] ConsumerCreateDto dto, CancellationToken cancellationToken)
        {
            try
            {
                
                var createConsumerCommand = new CreateEntityCommand<Domain.Entities.Consumer.Consumer, ConsumerCreateDto, Guid>(dto);
                var consumerResult = await _mediator.Send(createConsumerCommand, cancellationToken);
                await _messageBusService.PublishAsync(
                    message: $"ConsumerCreated|{_actor}",
                    payload: consumerResult,
                    topicName: _azureServiceBusOptions.TopicName
                );
                return Ok(consumerResult);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating consumer", error = ex.Message });
            }
        }

        [HttpPost("getlist")]
        public async Task<IActionResult> GetConsumers(
                                [FromBody] ConsumerListRequestDto request,
                                CancellationToken cancellationToken = default)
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


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var query = new GetEntityByIdQuery<Domain.Entities.Consumer.Consumer, ConsumerReadDto>(id);

            var result = await _mediator.Send(query, cancellationToken);
            HashConsumerData(result);
            await _messageBusService.PublishAsync(
            message: $"ConsumerFetchedById|{_actor}",
            payload: result,
            topicName: _azureServiceBusOptions.TopicName
            );
            return Ok(result);
        }

        private void HashConsumerData(ConsumerReadDto consumer)
        {
            if(consumer == null) return;

            HashCollection(consumer.Emails, e => e.Email, (e, value) => e.Email = value);
            HashCollection(consumer.Phones, p => p.PhoneNumber, (p, value) => p.PhoneNumber = value);
            HashCollection(consumer.Devices, d => d.DeviceIdentifier, (d, value) => d.DeviceIdentifier = value);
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

                var result = $"{insertCount} databrokers selection updated & {deleteCount} databrokers unselection updated";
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
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }
        [HttpGet("GetDropRequestByConsumerGuid")]
        public async Task<IActionResult> GetDropRequestByConsumerGuid([FromQuery] Guid consumerGuid, CancellationToken cancellationToken)
        {
            try
            {
                var predicates = new List<Expression<Func<DropRequest, bool>>>
                {
                    dr => dr.ConsumerGuid == consumerGuid
                };

                var includes = new List<Expression<Func<DropRequest, object>>>
                {
                    dr => dr.Status,
                    dr => dr.Status.StatusType,
                    dr => dr.DropRequestStatuses
                };

                var query = new GenericQueryList<DropRequest, DropRequestReadDto>(predicates, includes);
                var result = await _mediator.Send(query, cancellationToken);

                if (result == null)
                {
                    return NoContent();
                }
                await _messageBusService.PublishAsync<object,DropRequestReadDto>(
                    messageType: $"DropRequestRead|{_actor}",
                    oldPayload: null,
                    newPayload: result,
                    topicName: _azureServiceBusOptions.TopicName
                );

                return Ok(result);
            }
            catch (Exception ex)
            {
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
                    return NotFound(new { message = "No DropRequest found for the given ConsumerGuid" });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }
        [HttpPost("DropRequest")]
        public async Task<IActionResult> PostDropRequest([FromBody] DropRequestSubmitDto requestDto, CancellationToken cancellationToken)
        {
            try
            {
                // Check if a drop request is present within the 45 day period
                var existingDropRequest = await GetActiveDropRequestWithin45Days(requestDto.ConsumerGuid, cancellationToken);

                if (existingDropRequest != null)
                {
                    if (existingDropRequest.DropRequestStatusId != DropRequestStatusIds.WithDrawByConsumer)
                    {
                        var addedDate = existingDropRequest.CreatedAt.ToString();
                        return BadRequest($"Only one request can be processed every 45 days, \r\nYour last request has been submitted and will be processed: {addedDate}");
                    }
                    else
                    {
                        // Reactivate withdrawn request
                        var updateDto = new DropRequestUpdateDto
                        {
                            Id = existingDropRequest.Id,
                            ConsumerGuid = requestDto.ConsumerGuid,
                            DropRequestStatusId = DropRequestStatusIds.PostedByConsumer
                        };

                        var updateCommand = new UpdateEntityCommand<DropRequest, DropRequestUpdateDto>(updateDto);
                        await _mediator.Send(updateCommand, cancellationToken);

                        return Ok(new { message = "Your deletion request has been reactivated", RequestId = existingDropRequest.Id });
                    }
                }
                else
                {
                    // Create new drop request
                    var createDto = new DropRequestCreateDto
                    {
                        Id = Guid.NewGuid(),
                        ConsumerGuid = requestDto.ConsumerGuid,
                        DropRequestStatusId = DropRequestStatusIds.PostedByConsumer,
                        SubmittedByAgent = requestDto.IsAuthorizedAgent
                    };

                    var createCommand = new CreateEntityCommand<DropRequest, DropRequestCreateDto, Guid>(createDto);
                    var result = await _mediator.Send(createCommand, cancellationToken);

                    return Ok(new { message = "Your deletion request has been submitted", RequestId = result });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing drop request", error = ex.Message });
            }
        }

        [HttpPut("DropRequest")]
        public async Task<IActionResult> PutDropRequest([FromBody] DropRequestUpdateDto requestDto, CancellationToken cancellationToken)
        {
            try
            {
                // Get the active drop request within 45 days
                var existingDropRequest = await GetActiveDropRequestWithin45Days(requestDto.ConsumerGuid, cancellationToken);

                if (existingDropRequest == null)
                {
                    return BadRequest("A drop request submitted within 45 days was not found");
                }

                // Check if request was accessed by data broker
                if (existingDropRequest.DropRequestStatusId == DropRequestStatusIds.PulledByDataBroker ||
                    existingDropRequest.DropRequestStatusId == DropRequestStatusIds.AcknowledgedByDataBroker ||
                    existingDropRequest.DropRequestStatusId == DropRequestStatusIds.CompletedByDataBroker)
                {
                    return BadRequest("Drop request has already been accessed by a data broker");
                }

                // Update the status
                var updateDto = new DropRequestUpdateDto
                {
                    Id = existingDropRequest.Id,
                    ConsumerGuid = requestDto.ConsumerGuid,
                    DropRequestStatusId = requestDto.WithdrawRequest
                        ? DropRequestStatusIds.WithDrawByConsumer
                        : DropRequestStatusIds.PostedByConsumer
                };

                var updateCommand = new UpdateEntityCommand<DropRequest, DropRequestUpdateDto>(updateDto);
                await _mediator.Send(updateCommand, cancellationToken);

                var message = requestDto.WithdrawRequest
                    ? "Your deletion request has been withdrawn"
                    : "Your deletion request has been reactivated";

                return Ok(new { message = message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating drop request", error = ex.Message });
            }
        }

        private async Task<DropRequest?> GetActiveDropRequestWithin45Days(Guid consumerGuid, CancellationToken cancellationToken)
        {
            var predicates = new List<Expression<Func<DropRequest, bool>>>
            {
                dr => dr.ConsumerGuid == consumerGuid && DateTime.Compare(DateTime.Now, dr.CreatedAt.AddDays(45)) < 0
            };

            var query = new GenericQueryList<DropRequest, DropRequestReadDto>(predicates, new List<Expression<Func<DropRequest, object>>>());
            var result = await _mediator.Send(query, cancellationToken);

            if (result != null)
            {
                return new DropRequest
                {
                    Id = result.Id,
                    ConsumerGuid = consumerGuid,
                    DropRequestStatusId = result.DropRequestStatusId,
                    CreatedAt = result.CreatedAt
                };
            }

            return null;
        }
        [HttpPut("UpdateDropRequest")]
        public async Task<IActionResult> UpdateDropRequest([FromBody] ConsumerIdentityFormDto consumerIdentityForm, CancellationToken cancellationToken)
        {
            try
            {
                if (consumerIdentityForm == null)
                {
                    return BadRequest(new { message = "Consumer identity form data cannot be null" });
                }

                // Update main consumer entity
                var consumerUpdateDto = new ConsumerReadDto
                {
                    Id = consumerIdentityForm.ConsumerGuid,
                    DateOfBirth = consumerIdentityForm.DateOfBirth,
                    Names = consumerIdentityForm.Names,
                    IsAuthorizedAgent = consumerIdentityForm.AuthorizedAgent,
                    Emails = consumerIdentityForm.EmailAddresses,
                    Phones = consumerIdentityForm.PhoneNumbers,
                    Devices = consumerIdentityForm.DeviceIdentifiers,
                    ZipCodes = consumerIdentityForm.ZipCodes
                };

                var updateCommand = new UpdateEntityCommand<CPPA.Domain.Entities.Consumer.Consumer, ConsumerReadDto>(consumerUpdateDto);
                await _mediator.Send(updateCommand, cancellationToken);

                // Process child entities (names, emails, phones, etc.)
                await ProcessChildEntities(consumerIdentityForm, cancellationToken);

                // Return the updated ConsumerIdentityFormDto
                return Ok(consumerIdentityForm);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating consumer identity", error = ex.Message });
            }
        }

        private async Task ProcessChildEntities(ConsumerIdentityFormDto consumerIdentityForm, CancellationToken cancellationToken)
        {
            // Process Names
            foreach (var nameDto in consumerIdentityForm.Names)
            {
                if (nameDto.DbId.HasValue)
                {
                    if (nameDto.ToDelete)
                    {
                        var deleteCommand = new DeleteEntityCommand<ConsumerName>(nameDto.DbId.Value);
                        await _mediator.Send(deleteCommand, cancellationToken);
                    }
                    else
                    {
                        // Update existing name
                        nameDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var updateCommand = new UpdateEntityCommand<ConsumerName, ConsumerNameDto>(nameDto);
                        await _mediator.Send(updateCommand, cancellationToken);
                    }
                }
                else
                {
                    if (await IsDuplicateName(consumerIdentityForm.ConsumerGuid, nameDto, cancellationToken))
                    {
                        continue;
                    }
                    // Create new name
                    nameDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                    var createCommand = new CreateEntityCommand<ConsumerName, ConsumerNameDto, Guid>(nameDto);
                    await _mediator.Send(createCommand, cancellationToken);
                }
            }

            // Process Emails
            foreach (var emailDto in consumerIdentityForm.EmailAddresses)
            {
                if (emailDto.DbId.HasValue)
                {
                    if (emailDto.ToDelete)
                    {
                        var deleteCommand = new DeleteEntityCommand<ConsumerEmail>(emailDto.DbId.Value);
                        await _mediator.Send(deleteCommand, cancellationToken);
                    }
                    else
                    {
                        // Update existing email
                        emailDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var updateCommand = new UpdateEntityCommand<ConsumerEmail, ConsumerEmailDto>(emailDto);
                        await _mediator.Send(updateCommand, cancellationToken);
                    }
                }
                else
                {
                    if (await IsDuplicateEmail(consumerIdentityForm.ConsumerGuid, emailDto, cancellationToken))
                    {
                        continue;
                    }
                    // Create new email
                    emailDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                    var createCommand = new CreateEntityCommand<ConsumerEmail, ConsumerEmailDto, Guid>(emailDto);
                    await _mediator.Send(createCommand, cancellationToken);
                }
            }

            // Process Phone Numbers
            foreach (var phoneDto in consumerIdentityForm.PhoneNumbers)
            {
                if (phoneDto.DbId.HasValue)
                {
                    if (phoneDto.ToDelete)
                    {
                        var deleteCommand = new DeleteEntityCommand<ConsumerPhone>(phoneDto.DbId.Value);
                        await _mediator.Send(deleteCommand, cancellationToken);
                    }
                    else
                    {
                        // Update existing phone
                        phoneDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var updateCommand = new UpdateEntityCommand<ConsumerPhone, ConsumerPhoneDto>(phoneDto);
                        await _mediator.Send(updateCommand, cancellationToken);
                    }
                }
                else
                {
                    if (await IsDuplicatePhone(consumerIdentityForm.ConsumerGuid, phoneDto, cancellationToken))
                    {
                        continue; 
                    }
                    // Create new phone
                    phoneDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                    var createCommand = new CreateEntityCommand<ConsumerPhone, ConsumerPhoneDto, Guid>(phoneDto);
                    await _mediator.Send(createCommand, cancellationToken);
                }
            }

            // Process Zip Codes
            foreach (var zipCodeDto in consumerIdentityForm.ZipCodes)
            {
                if (zipCodeDto.DbId.HasValue)
                {
                    if (zipCodeDto.ToDelete)
                    {
                        var deleteCommand = new DeleteEntityCommand<ConsumerZipCode>(zipCodeDto.DbId.Value);
                        await _mediator.Send(deleteCommand, cancellationToken);
                    }
                    else
                    {
                        // Update existing zip code
                        zipCodeDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var updateCommand = new UpdateEntityCommand<ConsumerZipCode, ConsumerZipCodeDto>(zipCodeDto);
                        await _mediator.Send(updateCommand, cancellationToken);
                    }
                }
                else
                {
                    if (await IsDuplicateZipCode(consumerIdentityForm.ConsumerGuid, zipCodeDto, cancellationToken))
                    {
                        continue; 
                    }
                    // Create new zip code
                    zipCodeDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                    var createCommand = new CreateEntityCommand<ConsumerZipCode, ConsumerZipCodeDto, Guid>(zipCodeDto);
                    await _mediator.Send(createCommand, cancellationToken);
                }
            }

            // Process Device Identifiers
            foreach (var deviceDto in consumerIdentityForm.DeviceIdentifiers)
            {
                if (deviceDto.DbId.HasValue)
                {
                    if (deviceDto.ToDelete)
                    {
                        var deleteCommand = new DeleteEntityCommand<ConsumerDevice>(deviceDto.DbId.Value);
                        await _mediator.Send(deleteCommand, cancellationToken);
                    }
                    else
                    {
                        if (await IsDuplicateDevice(consumerIdentityForm.ConsumerGuid, deviceDto, cancellationToken))
                        {
                            continue; 
                        }
                        // Update existing device
                        deviceDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                        var updateCommand = new UpdateEntityCommand<ConsumerDevice, ConsumerDeviceDto>(deviceDto);
                        await _mediator.Send(updateCommand, cancellationToken);
                    }
                }
                else
                {
                    // Create new device
                    deviceDto.ConsumerGuid = consumerIdentityForm.ConsumerGuid;
                    var createCommand = new CreateEntityCommand<ConsumerDevice, ConsumerDeviceDto, Guid>(deviceDto);
                    await _mediator.Send(createCommand, cancellationToken);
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
    }
}
