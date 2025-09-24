using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Infrastructure.Messaging;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;

namespace CPPA.DROP.DataBroker.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CountryController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<CountryController> _logger;
        private readonly IMessageBusService _messageBusService;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
        private readonly string _actor;
        public CountryController(IMediator mediator, ICurrentUserService currentUserService, ILogger<CountryController> logger, IMessageBusService messageBusService, IOptions<AzureServiceBusOptions> azureServiceBusOptions)
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
            _logger = logger;
            _messageBusService = messageBusService;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _actor = $"{_currentUserService.UserId}:{_currentUserService.UserName}";
        }


        [HttpGet("List")]
        public async Task<IActionResult> GetCountryListData(CancellationToken cancellationToken)
        {
            try
            {
                var existingQuery = new ListEntitiesQuery<CountryList, CountryListDto>(pageNumber: 1,
                        pageSize: int.MaxValue);
                var existingDto = await _mediator.Send(existingQuery, cancellationToken);


                await _messageBusService.PublishAsync(
                    message: $"GetCountryListData|{_actor}",
                    payload: existingDto,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(existingDto.Items);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetCountryListData Get failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

    }
}
