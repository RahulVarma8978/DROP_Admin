using CPPA.Application.Common.CQRS;
using CPPA.Application.Common.CQRS.DataBroker;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Infrastructure.Messaging;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Filtering;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Amqp.Framing;
using Microsoft.Extensions.Options;
using NetTopologySuite.Index.HPRtree;
using System.Linq.Expressions;

namespace CPPA.DROP.DataBroker.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DropdownController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<DropdownController> _logger;
        private readonly IMessageBusService _messageBusService;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
        private readonly string _actor;
        public DropdownController(IMediator mediator, ICurrentUserService currentUserService, ILogger<DropdownController> logger, IMessageBusService messageBusService, IOptions<AzureServiceBusOptions> azureServiceBusOptions)
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
            _logger = logger;
            _messageBusService = messageBusService;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _actor = $"{_currentUserService.UserId}:{_currentUserService.UserName}";
        }


        [HttpGet("{name}")]
        public async Task<IActionResult> GetDropdownData(string name, CancellationToken cancellationToken)
        {
            try
            {


                var guid = name.ToLower() switch
                {
                    "country" => "cd849b5b-89f5-484f-8c96-8294c956d3b7",
                    "state" => "e8708f99-36a0-4e39-ae1f-1daa2deab6d6",
                    _ => null // fallback if no match
                };

                if (string.IsNullOrWhiteSpace(guid))
                {
                    return BadRequest(new { errorMessage = $"Invalid dropdown type: {name}" });
                }

                var predicates = new List<Expression<Func<LookUpCode, bool>>>
                 {
                     d => d.StatusTypeId == Guid.Parse(guid)
                 };



                var existingQuery = new ListEntitiesQuery<LookUpCode, LookUpCodeDto>(pageNumber: 1,
                        pageSize: int.MaxValue);
                var existingDto = await _mediator.Send(existingQuery, cancellationToken);


                await _messageBusService.PublishAsync(
                    message: $"DropdownFetched|{_actor}",
                    payload: existingDto,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(existingDto.Items.Where(s => s.StatusTypeId == Guid.Parse(guid)).Select(s => new LookUpCodeDto { Name = s.Name, Description = s.Description, Id = s.Id, Order = s.Order }).ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError($"DropdownFetched Get failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }


    }
}
