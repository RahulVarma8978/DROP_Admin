using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CPPA.DROP.DataBroker.API.Controllers
{
    [AllowAnonymous]
    [Route("api/data")]
    [ApiController]
    public class DataDownloadController : ControllerBase
    {
        [HttpGet("download")]
        public IActionResult Download()
        {
            // Access DataBrokerId from HttpContext.Items
            var dataBrokerId = HttpContext.Items["DataBrokerId"]?.ToString();

            if (string.IsNullOrEmpty(dataBrokerId))
                return Unauthorized();

            // Load user-specific data or file
            var data = new
            {
                UserId = dataBrokerId,
                Timestamp = DateTime.Now,
                Message = "Here is your downloadable data."
            };

            return Ok(data);
        }
    }
}
