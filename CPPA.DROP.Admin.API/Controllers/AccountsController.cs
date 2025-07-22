using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Infrastructure.Messaging;
using CPPA.SharedKernel.DTOs.CppaUsers;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;

namespace CPPA.DROP.Admin.API.Controllers.AccountsController
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<AccountsController> _logger;
        private readonly IMessageBusService _messageBusService;
        private readonly ICurrentUserService _currentUserService;
        private INotificationService _notificationService;
        private readonly IConfiguration _configuration;
        private readonly string _actor;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;

        public AccountsController(IMediator mediator, ILogger<AccountsController> logger, IMessageBusService messageBusService, ICurrentUserService currentUserService, INotificationService notificationService, IConfiguration configuration,
            IOptions<AzureServiceBusOptions> azureServiceBusOptions)
        {
            _mediator = mediator;
            _logger = logger;
            _messageBusService = messageBusService;
            _currentUserService = currentUserService;
            _notificationService = notificationService;
            _configuration = configuration;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _actor = $"{_currentUserService.UserId}:{_currentUserService.UserName}";
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateCppaUsers([FromBody] CppaUserCreateDto cppaUsersDto, CancellationToken cancellationToken)
        {
            if (cppaUsersDto == null)
            {
                return BadRequest(new { errorMessage = "Cppa User DTO cannot be null." });
            }
            try
            {
                var command = new CreateEntityCommand<CppaUser, CppaUserCreateDto, Guid>(cppaUsersDto);
                var result = await _mediator.Send(command, cancellationToken);

                await _messageBusService.PublishAsync(
                message: $"CppaUserCreated|{_actor}",
                payload: result,
                topicName: _azureServiceBusOptions.TopicName);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"CppaUser Create failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }

        }
        [HttpGet("getlist")]
        public async Task<IActionResult> GetCppaUsers([FromQuery] CppaUserListRequestDto request, CancellationToken cancellationToken = default)
        {
            Expression<Func<CppaUser, object>>[] includes =
            {
                e => e.StatusCode
            };

            try
            {

                var query = new ListEntitiesQuery<CppaUser, CppaUserReadDto>(
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                filters: null,
                includes: includes);

                var result = await _mediator.Send(query, cancellationToken);

                await _messageBusService.PublishAsync(
                   message: $"GetCppaUsers|{_actor}",
                   payload: result,
                   topicName: _azureServiceBusOptions.TopicName);

                return Ok(result);

            }
            catch (Exception ex)
            {
                _logger.LogError($"GetCppaUsers failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }
    }
}
