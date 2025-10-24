using CPPA.Infrastructure.Messaging;
using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CPPA.DROP.Admin.API.Controllers
{
    [AllowAnonymous]
    [Route("api/verification")]
    [ApiController]
    public class PhoneVerificationController : ControllerBase
    {
        private readonly IVerificationService _verificationService;
        private readonly IMessageBusService _messageBusService;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<PhoneVerificationController> _logger;
        private readonly string _actor;

        public PhoneVerificationController(
            IVerificationService verificationService,
            IMessageBusService messageBusService,
            IOptions<AzureServiceBusOptions> azureServiceBusOptions,
            ICurrentUserService currentUserService,
            ILogger<PhoneVerificationController> logger)
        {
            _verificationService = verificationService;
            _messageBusService = messageBusService;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _currentUserService = currentUserService;
            _logger = logger;
            _actor = $"{_currentUserService?.UserId}:{_currentUserService?.UserName}";
        }

        [HttpPost("initiate")]
        public async Task<IActionResult> InitiateVerification([FromBody] PhoneVerificationRequest request)
        {
            try
            {
                await _verificationService.InitiateVerificationAsync(request.UserId, request.PhoneNumber, "sms");

                await _messageBusService.PublishAsync(
                    message: $"PhoneVerificationInitiated|{_actor}",
                    payload: new { UserId = request.UserId, PhoneNumber = request.PhoneNumber },
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok("Verification code sent");
            }
            catch (ArgumentException ex)
            {
                _logger.LogError($"Phone verification initiate failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"PhoneVerificationInitiatedError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName);

                return BadRequest(ex.Message);
            }
        }

        [HttpPost("verify")]
        public async Task<IActionResult> VerifyCode([FromBody] PhoneVerificationRequest request)
        {
            try
            {
                bool verified = await _verificationService.VerifyCodeAsync(request.UserId, request.PhoneNumber, request.Code, "sms");

                await _messageBusService.PublishAsync(
                    message: $"PhoneVerificationVerified|{_actor}",
                    payload: new { UserId = request.UserId, PhoneNumber = request.PhoneNumber, Verified = verified },
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(new { verified });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError($"Phone verification verify failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"PhoneVerificationVerifiedError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName);

                return BadRequest(ex.Message);
            }
        }

        [HttpPost("resend")]
        public async Task<IActionResult> ResendVerification([FromBody] PhoneVerificationRequest request)
        {
            try
            {
                await _verificationService.ResendVerificationAsync(request.UserId, request.PhoneNumber, "sms");

                await _messageBusService.PublishAsync(
                    message: $"PhoneVerificationResent|{_actor}",
                    payload: new { UserId = request.UserId, PhoneNumber = request.PhoneNumber },
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok("Verification code resent");
            }
            catch (ArgumentException ex)
            {
                _logger.LogError($"Phone verification resend failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"PhoneVerificationResentError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName);

                return BadRequest(ex.Message);
            }
        }
    }
}