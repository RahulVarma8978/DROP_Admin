using CPPA.SharedKernel.DTOs.Security;
using CPPA.SharedKernel.Settings;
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

    public RecaptchaController(IOptions<RecaptchaSettings> settings, HttpClient httpClient, ILogger<RecaptchaController> logger)
    {
        _settings = settings.Value ?? throw new ArgumentNullException(nameof(settings));
        _httpClient = httpClient;
        _logger = logger;
    }

    [HttpPost("verify")]
    public async Task<IActionResult> VerifyAsync([FromBody] RecaptchaVerifyRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request?.Token))
        {
            _logger.LogWarning("Missing reCAPTCHA token.");
            return BadRequest(new { success = false, message = "Missing reCAPTCHA token." });
        }

        if (string.IsNullOrWhiteSpace(_settings.SecretKey))
        {
            _logger.LogError("reCAPTCHA Secret Key is not configured.");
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
            return BadRequest(new { success = false, message = "Invalid reCAPTCHA response." });
        }

        if (recaptchaResult.Success && recaptchaResult.Score >= 0.5)
        {
            _logger.LogInformation("reCAPTCHA passed. Score: {Score}", recaptchaResult.Score);
            return Ok(new { success = true, score = recaptchaResult.Score });
        }

        _logger.LogWarning("reCAPTCHA failed. Score: {Score}, Errors: {Errors}", recaptchaResult.Score, string.Join(",", recaptchaResult.ErrorCodes ?? new()));
        return BadRequest(new { success = false, score = recaptchaResult.Score, errorCodes = recaptchaResult.ErrorCodes });
    }
}
