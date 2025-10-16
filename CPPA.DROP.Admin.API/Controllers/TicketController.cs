using CPPA.Application.Common.CQRS;
using CPPA.Infrastructure.Messaging;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.Zendesk;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CPPA.DROP.Admin.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly IZendeskService _zendeskService;
        private readonly ILogger<TicketsController> _logger;
        private readonly IMessageBusService _messageBusService;
        private readonly ICurrentUserService _currentUserService;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
        private readonly IMediator _mediator;
        private readonly string _actor;

        public TicketsController(
            IZendeskService zendeskService,
            ILogger<TicketsController> logger,
            IMessageBusService messageBusService,
            ICurrentUserService currentUserService,
            IOptions<AzureServiceBusOptions> azureServiceBusOptions,
            IMediator mediator)
        {
            _zendeskService = zendeskService;
            _logger = logger;
            _messageBusService = messageBusService;
            _currentUserService = currentUserService;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _mediator = mediator;
            _actor = $"{_currentUserService.UserId}:{_currentUserService.UserName}";
        }
        [AllowAnonymous]
        [HttpGet("statistics")]
        public async Task<IActionResult> GetTicketStatistics(CancellationToken cancellationToken)
        {
            try
            {
                var result = await _zendeskService.GetTicketStatisticsAsync(cancellationToken);

                if (!result.Success)
                {
                    _logger.LogError($"Failed to get ticket statistics: {result.Error}");
                    return BadRequest(new { errorMessage = result.Error });
                }

                await _messageBusService.PublishAsync(
                    message: $"TicketStatisticsFetched|{_actor}",
                    payload: result.Data,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while getting ticket statistics");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }
        [AllowAnonymous]
        [HttpGet("unassigned/count")]
        public async Task<IActionResult> GetUnassignedTicketsCount(CancellationToken cancellationToken)
        {
            try
            {
                var result = await _zendeskService.GetUnassignedTicketsCountAsync(cancellationToken);

                if (!result.Success)
                {
                    _logger.LogError($"Failed to get unassigned tickets count: {result.Error}");
                    return BadRequest(new { errorMessage = result.Error });
                }

                await _messageBusService.PublishAsync(
                    message: $"UnassignedTicketsCountFetched|{_actor}",
                    payload: result.Data,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while getting unassigned tickets count");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }
        [AllowAnonymous]
        [HttpGet("unassigned")]
        public async Task<IActionResult> GetUnassignedTickets(CancellationToken cancellationToken)
        {
            try
            {
                var result = await _zendeskService.GetUnassignedTicketsAsync(cancellationToken);

                if (!result.Success)
                {
                    _logger.LogError($"Failed to get unassigned tickets: {result.Error}");
                    return BadRequest(new { errorMessage = result.Error });
                }

                await _messageBusService.PublishAsync(
                    message: $"UnassignedTicketsFetched|{_actor}",
                    payload: new { Count = result.Data?.Count ?? 0 },
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while getting unassigned tickets");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }
        [AllowAnonymous]
        [HttpGet("consumers/statistics")]
        public async Task<IActionResult> GetConsumerStatistics(CancellationToken cancellationToken)
        {
            try
            {
                var query = new ListEntitiesQuery<Domain.Entities.Consumer.Consumer, ConsumerReadDto>(
                    pageNumber: 1,
                    pageSize: int.MaxValue);

                var result = await _mediator.Send(query, cancellationToken);

                if (result == null)
                {
                    _logger.LogError("Failed to get consumer statistics: result is null");
                    return BadRequest(new { errorMessage = "Failed to retrieve consumer data" });
                }

                var currentYear = DateTime.Now.Year;
                var registeredThisYear = result.Items.Count(c => c.CreatedAt.Year == currentYear);

                var statistics = new ConsumerListResponseDto
                {
                    Items = result.Items,
                    TotalRecords = result.TotalRecords,
                    PageNumber = result.PageNumber,
                    PageSize = result.PageSize
                };

                await _messageBusService.PublishAsync(
                    message: $"ConsumerStatisticsFetched|{_actor}",
                    payload: new { TotalConsumers = statistics.TotalRecords, RegisteredThisYear = registeredThisYear },
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while getting consumer statistics");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }
        [AllowAnonymous]
        [HttpGet("droprequests/ratings")]
        public async Task<IActionResult> GetDropRequestRatings(CancellationToken cancellationToken)
        {
            try
            {
                var query = new ListEntitiesQuery<Domain.Entities.CpaaAdmin.DropRequest, DropRequestReadDto>(
                    pageNumber: 1,
                    pageSize: int.MaxValue);

                var result = await _mediator.Send(query, cancellationToken);

                if (result == null)
                {
                    _logger.LogError("Failed to get drop request ratings: result is null");
                    return BadRequest(new { errorMessage = "Failed to retrieve drop request data" });
                }

                // Count ratings by score (1-5)
                var ratingsCount = new Dictionary<int, int>
                {
                    { 1, 0 },
                    { 2, 0 },
                    { 3, 0 },
                    { 4, 0 },
                    { 5, 0 }
                };

                foreach (var dropRequest in result.Items)
                {
                    if (dropRequest.Rating.HasValue && dropRequest.Rating.Value >= 1 && dropRequest.Rating.Value <= 5)
                    {
                        ratingsCount[(int)dropRequest.Rating.Value]++;
                    }
                }

                var ratingsStatistics = new
                {
                    Rating1 = ratingsCount[1],
                    Rating2 = ratingsCount[2],
                    Rating3 = ratingsCount[3],
                    Rating4 = ratingsCount[4],
                    Rating5 = ratingsCount[5]
                };

                await _messageBusService.PublishAsync(
                    message: $"DropRequestRatingsFetched|{_actor}",
                    payload: ratingsStatistics,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(ratingsStatistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while getting drop request ratings");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }
    }
}