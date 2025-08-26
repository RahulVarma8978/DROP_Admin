using CPPA.Infrastructure.Messaging;
using CPPA.Infrastructure.Zendesk;
using CPPA.SharedKernel.DTOs;
using CPPA.SharedKernel.DTOs.Zendesk;
using CPPA.SharedKernel.Interfaces;
using iText.Layout;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace CPPA.DROP.DataBroker.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ZendeskController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<ZendeskController> _logger;
        private readonly IMessageBusService _messageBusService;
        private readonly IZendeskService _zendeskService;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
      
        private readonly string _actor;
     
        public ZendeskController(IMediator mediator, ICurrentUserService currentUserService,
            ILogger<ZendeskController> logger, IMessageBusService messageBusService,
            IOptions<AzureServiceBusOptions> azureServiceBusOptions,
            IOptions<ZendeskOptions> zendeskOptions,
             IZendeskService zendeskService
            )
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
            _logger = logger;
            _messageBusService = messageBusService;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _actor = $"{_currentUserService.UserId}:{_currentUserService.UserName}";           
            _zendeskService = zendeskService;
        }


        [HttpPost("Create")]
        public async Task<ActionResult<ApiResult>> Create([FromBody] ContactFormModel form, CancellationToken ct)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            try
            {
                var result = await _zendeskService.CreateTicketAsync(form, ct);
                if (!result.Success)
                {
                    _logger.LogWarning("Zendesk create failed: {Error}", result.Error);
                    return StatusCode(502, result); // Bad gateway to signal upstream failure
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Zendesk create exception");
                return StatusCode(500, new ApiResult() { Error = ex.Message, Success = false });
            }
        }

       
    }
}
