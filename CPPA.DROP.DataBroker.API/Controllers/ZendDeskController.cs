using CPPA.Domain.Entities.Consumer;
using CPPA.Infrastructure.Messaging;
using CPPA.Infrastructure.Zendesk;
using CPPA.SharedKernel.DTOs;
using CPPA.SharedKernel.DTOs.Consumers;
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
using System.Threading;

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

                var complaintDto = new ComplaintDto
                {
                    ContactPhoneNumber = form.Phone,
                    ContactFirstName = form.FirstName,
                    ContactLastName = form.LastName,
                    ContactEmail = form.Email,
                    ContactMiddleName = form.MiddleName,
                    ContactSuffix = form.Suffix,
                    StatusId = Guid.Parse("27926C73-5C8E-44F4-9086-3E8C22BA10C7"),
                    ZendeskTicketID = result.Message,
                    AdditionalInformation = form.Message,
                    Category = "Databroker",
                    ContactReasonId = Guid.Parse("D7973034-EF7D-488C-8F40-54E12826B28A"),
                };
                var createCommand = new CreateEntityCommand<Complaint, ComplaintDto, Guid>(complaintDto);
                var response = await _mediator.Send(createCommand, ct);
                await _messageBusService.PublishAsync(
                    message: $"ComplaintCreated|{_actor}",
                    payload: new { ComplaintId = result},
                    topicName: _azureServiceBusOptions.TopicName
                );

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
