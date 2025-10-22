using CPPA.Infrastructure.Messaging;
using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CPPA.DROP.Admin.API.Controllers
{
    [AllowAnonymous]
    [Route("api/email-verification")]
    [ApiController]
    public class EmailVerificationController : ControllerBase
    {
        private readonly IVerificationService _verificationService;
        private readonly IMessageBusService _messageBusService;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<EmailVerificationController> _logger;
        private readonly string _actor;

        public EmailVerificationController(
            IVerificationService verificationService,
            IMessageBusService messageBusService,
            IOptions<AzureServiceBusOptions> azureServiceBusOptions,
            ICurrentUserService currentUserService,
            ILogger<EmailVerificationController> logger)
        {
            _verificationService = verificationService;
            _messageBusService = messageBusService;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _currentUserService = currentUserService;
            _logger = logger;
            _actor = $"{_currentUserService?.UserId}:{_currentUserService?.UserName}";
        }

        [HttpPost("initiate")]
        public async Task<IActionResult> InitiateVerification([FromBody] EmailVerificationRequest request)
        {
            try
            {
                await _verificationService.InitiateVerificationAsync(request.UserId, request.Email, "email");

                await _messageBusService.PublishAsync(
                    message: $"EmailVerificationInitiated|{_actor}",
                    payload: new { UserId = request.UserId, Email = request.Email },
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok("Verification code sent");
            }
            catch (ArgumentException ex)
            {
                _logger.LogError($"Email verification initiate failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"EmailVerificationInitiatedError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName);

                return BadRequest(ex.Message);
            }
        }

        [HttpPost("verify")]
        public async Task<IActionResult> VerifyCode([FromBody] EmailVerificationRequest request)
        {
            try
            {
                bool verified = await _verificationService.VerifyCodeAsync(request.UserId, request.Email, request.Code, "email");

                await _messageBusService.PublishAsync(
                    message: $"EmailVerificationVerified|{_actor}",
                    payload: new { UserId = request.UserId, Email = request.Email, Verified = verified },
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(new { verified });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError($"Email verification verify failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"EmailVerificationVerifiedError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName);

                return BadRequest(ex.Message);
            }
        }

        [HttpPost("resend")]
        public async Task<IActionResult> ResendVerification([FromBody] EmailVerificationRequest request)
        {
            try
            {
                await _verificationService.ResendVerificationAsync(request.UserId, request.Email, "email");

                await _messageBusService.PublishAsync(
                    message: $"EmailVerificationResent|{_actor}",
                    payload: new { UserId = request.UserId, Email = request.Email },
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok("Verification code resent");
            }
            catch (ArgumentException ex)
            {
                _logger.LogError($"Email verification resend failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"EmailVerificationResentError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName);

                return BadRequest(ex.Message);
            }
        }

        [HttpPost("send-confirmation")]
        public async Task<IActionResult> SendConfirmationEmail([FromBody] ConfirmationEmailRequest request)
        {
            try
            {
                await _verificationService.SendConfirmationEmailAsync(request.UserId, request.Email, request.Message);

                await _messageBusService.PublishAsync(
                    message: $"ConfirmationEmailSent|{_actor}",
                    payload: new { UserId = request.UserId, Email = request.Email },
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok("Confirmation email sent");
            }
            catch (ArgumentException ex)
            {
                _logger.LogError($"Confirmation email send failed: {ex.Message}");

                await _messageBusService.PublishAsync(
                    message: $"ConfirmationEmailSentError|{_actor}",
                    payload: ex.Message,
                    topicName: _azureServiceBusOptions.TopicName);

                return BadRequest(ex.Message);
            }
        }
    }
}