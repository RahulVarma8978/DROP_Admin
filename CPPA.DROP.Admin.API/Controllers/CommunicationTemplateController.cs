using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.Consumers;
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

namespace CPPA.DROP.Admin.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class CommunicationTemplateController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CommunicationTemplateController> _logger;
        private INotificationService _notificationService;
        private readonly IConfiguration _configuration;
        public CommunicationTemplateController(IMediator mediator, ILogger<CommunicationTemplateController> logger, INotificationService notificationService, IConfiguration configuration)
        {
            _mediator = mediator;
            _logger = logger;
            _notificationService = notificationService;
            _configuration = configuration;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var query = new GetEntityByIdQuery<CppaUser, CppaUserReadDto>(id);
            var result = await _mediator.Send(query, cancellationToken);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

    }
}
