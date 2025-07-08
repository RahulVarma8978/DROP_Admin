using CPPA.Application.Common.CQRS;
using CPPA.Application.Common.CQRS.Consumer;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace CPPA.DROP.Consumer.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsumerController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ConsumerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("CreateConsumer")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateConsumer([FromBody] ConsumerCreateDto dto, CancellationToken cancellationToken)
        {
            try
            {
                
                var createConsumerCommand = new CreateEntityCommand<Domain.Entities.Consumer.Consumer, ConsumerCreateDto, Guid>(dto);
                var consumerResult = await _mediator.Send(createConsumerCommand, cancellationToken);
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
            return Ok(result);
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var query = new GetEntityByIdQuery<Domain.Entities.Consumer.Consumer, ConsumerReadDto>(id);

            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result);
        }
        [HttpGet("GetAllDataBrokers")]
        public async Task<IActionResult> GetAllDataBrokers(Guid requestId, CancellationToken cancellationToken)
        {
            try
            {
                var query = new GetAllDataBrokersQuery(requestId);
                var result = await _mediator.Send(query, cancellationToken);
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

                    if (existingDto != null)
                    {
                        var deleteCommand = new DeleteEntityCommand<DropRequestExcludedDataBroker>(existingDto.Id);
                        await _mediator.Send(deleteCommand, cancellationToken);
                        deleteCount++;
                    }
                }

                var result = $"{insertCount} databrokers selection updated & {deleteCount} databrokers unselection updated";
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
                    return StatusCode(204); // No Content
                }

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
    }
}
