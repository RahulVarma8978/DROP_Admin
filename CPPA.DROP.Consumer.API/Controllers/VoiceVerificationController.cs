using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Requests;
using CPPA.Infrastructure.Messaging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;

namespace CPPA.DROP.Consumer.API.Controllers
{
    [Route("api/voice-verification")]
    [ApiController]
    public class VoiceVerificationController : ControllerBase
    {
        private readonly IVerificationService _verificationService;
        private readonly IMessageBusService _messageBusService;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<VoiceVerificationController> _logger;
        private readonly string _actor;

        public VoiceVerificationController(
            IVerificationService verificationService,
            IMessageBusService messageBusService,
            IOptions<AzureServiceBusOptions> azureServiceBusOptions,
            ICurrentUserService currentUserService,
            ILogger<VoiceVerificationController> logger)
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
                await _verificationService.InitiateVerificationAsync(request.UserId, request.PhoneNumber, "voice");

                await _messageBusService.PublishAsync(
                    message: $"VoiceVerificationInitiated|{_actor}",
                    payload: new { UserId = request.UserId, PhoneNumber = request.PhoneNumber },
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok("Verification code sent via voice call");
            }
            catch (ArgumentException ex)
            {
                _logger.LogError($"Voice verification initiate failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"VoiceVerificationInitiatedError|{_actor}",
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
                bool verified = await _verificationService.VerifyCodeAsync(request.UserId, request.PhoneNumber, request.Code, "voice");

                await _messageBusService.PublishAsync(
                    message: $"VoiceVerificationVerified|{_actor}",
                    payload: new { UserId = request.UserId, PhoneNumber = request.PhoneNumber, Verified = verified },
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(new { verified });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError($"Voice verification verify failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"VoiceVerificationVerifiedError|{_actor}",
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
                await _verificationService.ResendVerificationAsync(request.UserId, request.PhoneNumber, "voice");

                await _messageBusService.PublishAsync(
                    message: $"VoiceVerificationResent|{_actor}",
                    payload: new { UserId = request.UserId, PhoneNumber = request.PhoneNumber },
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok("Verification code resent via voice call");
            }
            catch (ArgumentException ex)
            {
                _logger.LogError($"Voice verification resend failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"VoiceVerificationResentError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName);

                return BadRequest(ex.Message);
            }
        }
    }
}