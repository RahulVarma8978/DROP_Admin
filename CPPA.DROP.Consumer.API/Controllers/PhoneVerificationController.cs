using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Requests;
using Microsoft.AspNetCore.Mvc;

namespace CPPA.DROP.Consumer.API.Controllers
{
    [Route("api/verification")]
    [ApiController]
    public class PhoneVerificationController : ControllerBase
    {
        private readonly IVerificationService _verificationService;

        public PhoneVerificationController(IVerificationService verificationService)
        {
            _verificationService = verificationService;
        }

        [HttpPost("initiate")]
        public async Task<IActionResult> InitiateVerification([FromBody] PhoneVerificationRequest request)
        {
            try
            {
                await _verificationService.InitiateVerificationAsync(request.UserId, request.PhoneNumber, "sms");
                return Ok("Verification code sent");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("verify")]
        public async Task<IActionResult> VerifyCode([FromBody] PhoneVerificationRequest request)
        {
            try
            {
                bool verified = await _verificationService.VerifyCodeAsync(request.UserId, request.PhoneNumber, request.Code, "sms");
                return Ok(new { verified });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("resend")]
        public async Task<IActionResult> ResendVerification([FromBody] PhoneVerificationRequest request)
        {
            try
            {
                await _verificationService.ResendVerificationAsync(request.UserId, request.PhoneNumber, "sms");
                return Ok("Verification code resent");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}