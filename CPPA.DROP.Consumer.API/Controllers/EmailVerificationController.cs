using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Requests;
using Microsoft.AspNetCore.Mvc;

namespace CPPA.DROP.Consumer.API.Controllers
{
    [Route("api/email-verification")]
    [ApiController]
    public class EmailVerificationController : ControllerBase
    {
        private readonly IVerificationService _verificationService;

        public EmailVerificationController(IVerificationService verificationService)
        {
            _verificationService = verificationService;
        }

        [HttpPost("initiate")]
        public async Task<IActionResult> InitiateVerification([FromBody] EmailVerificationRequest request)
        {
            try
            {
                await _verificationService.InitiateVerificationAsync(request.UserId, request.Email, "email");
                return Ok("Verification code sent");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("verify")]
        public async Task<IActionResult> VerifyCode([FromBody] EmailVerificationRequest request)
        {
            try
            {
                bool verified = await _verificationService.VerifyCodeAsync(request.UserId, request.Email, request.Code, "email");
                return Ok(new { verified });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("resend")]
        public async Task<IActionResult> ResendVerification([FromBody] EmailVerificationRequest request)
        {
            try
            {
                await _verificationService.ResendVerificationAsync(request.UserId, request.Email, "email");
                return Ok("Verification code resent");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("send-confirmation")]
        public async Task<IActionResult> SendConfirmationEmail([FromBody] ConfirmationEmailRequest request)
        {
            try
            {
                await _verificationService.SendConfirmationEmailAsync(request.UserId, request.Email, request.Message);
                return Ok("Confirmation email sent");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}