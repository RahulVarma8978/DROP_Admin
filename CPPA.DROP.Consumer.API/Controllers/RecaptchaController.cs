using CPPA.SharedKernel.DTOs.Security;
using CPPA.SharedKernel.Settings;
using CPPA.SharedKernel.Interfaces;
using CPPA.Infrastructure.Messaging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http;
using System.Text.Json;

namespace CPPA.DROP.Admin.API.Controllers.Security;

[Route("api/recaptcha")]
[ApiController]
public class RecaptchaController : ControllerBase
{
    private readonly RecaptchaSettings _settings;
    private readonly HttpClient _httpClient;
    private readonly ILogger<RecaptchaController> _logger;
    private readonly IMessageBusService _messageBusService;
    private readonly AzureServiceBusOptions _azureServiceBusOptions;
    private readonly string _actor;

    public RecaptchaController(
        IOptions<RecaptchaSettings> settings,
        HttpClient httpClient,
        ILogger<RecaptchaController> logger,
        IMessageBusService messageBusService,
        IOptions<AzureServiceBusOptions> azureServiceBusOptions,
        ICurrentUserService currentUserService)
    {
        _settings = settings.Value ?? throw new ArgumentNullException(nameof(settings));
        _httpClient = httpClient;
        _logger = logger;
        _messageBusService = messageBusService;
        _azureServiceBusOptions = azureServiceBusOptions.Value;
        _actor = $"{currentUserService?.UserId ?? "Anonymous"}:{currentUserService?.UserName ?? "Anonymous"}";
    }

    [HttpPost("verify")]
    public async Task<IActionResult> VerifyAsync([FromBody] RecaptchaVerifyRequestDto request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request?.Token))
            {
                _logger.LogWarning("Missing reCAPTCHA token.");

                await _messageBusService.PublishAsync(
                    message: $"RecaptchaVerifyError|{_actor}",
                    payload: "Missing reCAPTCHA token",
                    topicName: _azureServiceBusOptions.TopicName);

                return BadRequest(new { success = false, message = "Missing reCAPTCHA token." });
            }

            if (string.IsNullOrWhiteSpace(_settings.SecretKey))
            {
                _logger.LogError("reCAPTCHA Secret Key is not configured.");

                await _messageBusService.PublishAsync(
                    message: $"RecaptchaVerifyError|{_actor}",
                    payload: "reCAPTCHA secret key not configured",
                    topicName: _azureServiceBusOptions.TopicName);

                return BadRequest(new { success = false, message = "reCAPTCHA secret key not configured." });
            }

            var verifyUrl = $"https://www.google.com/recaptcha/api/siteverify?secret={_settings.SecretKey}&response={request.Token}";
            var response = await _httpClient.PostAsync(verifyUrl, null);
            var json = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var recaptchaResult = JsonSerializer.Deserialize<RecaptchaVerifyResponseDto>(json, options);

            if (recaptchaResult is null)
            {
                _logger.LogError("Failed to deserialize reCAPTCHA response: {Json}", json);

                await _messageBusService.PublishAsync(
                    message: $"RecaptchaVerifyError|{_actor}",
                    payload: "Invalid reCAPTCHA response",
                    topicName: _azureServiceBusOptions.TopicName);

                return BadRequest(new { success = false, message = "Invalid reCAPTCHA response." });
            }

            if (recaptchaResult.Success && recaptchaResult.Score >= 0.5)
            {
                _logger.LogInformation("reCAPTCHA passed. Score: {Score}", recaptchaResult.Score);

                await _messageBusService.PublishAsync(
                    message: $"RecaptchaVerified|{_actor}",
                    payload: new { Success = true, Score = recaptchaResult.Score },
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(new { success = true, score = recaptchaResult.Score });
            }

            _logger.LogWarning("reCAPTCHA failed. Score: {Score}, Errors: {Errors}", recaptchaResult.Score, string.Join(",", recaptchaResult.ErrorCodes ?? new()));

            await _messageBusService.PublishAsync(
                message: $"RecaptchaVerifyFailed|{_actor}",
                payload: new { Success = false, Score = recaptchaResult.Score, ErrorCodes = recaptchaResult.ErrorCodes },
                topicName: _azureServiceBusOptions.TopicName);

            return BadRequest(new { success = false, score = recaptchaResult.Score, errorCodes = recaptchaResult.ErrorCodes });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RecaptchaVerify failed");

            await _messageBusService.PublishAsync(
                message: $"RecaptchaVerifyError|{_actor}",
                payload: ex.Message,
                topicName: _azureServiceBusOptions.TopicName);

            return StatusCode(500, new { success = false, message = "An error occurred while verifying reCAPTCHA", error = ex.Message });
        }
    }
}