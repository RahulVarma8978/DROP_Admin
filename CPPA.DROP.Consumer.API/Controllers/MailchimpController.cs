using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Requests;
using CPPA.Infrastructure.Messaging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using CPPA.SharedKernel.DTOs.Consumers;

namespace CPPA.DROP.Consumer.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MailchimpController : ControllerBase
    {
        private readonly IMailchimpService _mailchimpService;

        public MailchimpController(IMailchimpService mailchimpService)
        {
            _mailchimpService = mailchimpService;
        }

        [HttpPost("subscribe")]
        public async Task<IActionResult> Subscribe([FromBody] SubscribeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                return BadRequest("Email is required");

            var success = await _mailchimpService.AddSubscriberAsync(request.Email, request.FirstName, request.LastName);
            if (success)
                return Ok(new { message = "Subscribed successfully" });
            else
                return StatusCode(500, new { message = "Subscription failed" });
        }
    }
}
