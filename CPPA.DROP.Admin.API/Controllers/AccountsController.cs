using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.CppaUsers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace CPPA.DROP.Admin.API.Controllers.AccountsController
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<AccountsController> _logger;
        private INotificationService _notificationService;
        private readonly IConfiguration _configuration;

        public AccountsController(IMediator mediator, ILogger<AccountsController> logger, INotificationService notificationService, IConfiguration configuration)
        {
            _mediator = mediator;
            _logger = logger;
            _notificationService = notificationService;
            _configuration = configuration;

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

            var query = new ListEntitiesQuery<CppaUser, CppaUserReadDto>(
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                filters: null,
                includes: includes);

            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result);
        }
    }
}
