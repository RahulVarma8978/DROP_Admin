using Azure.Core;
using CPPA.Application.Common.CQRS;
using CPPA.Application.Common.CQRS.DataBroker;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Infrastructure.Messaging;
using CPPA.Infrastructure.Zendesk;
using CPPA.SharedKernel.DTOs;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.DTOs.Zendesk;
using CPPA.SharedKernel.Filtering;
using CPPA.SharedKernel.Interfaces;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Amqp.Framing;
using Microsoft.Extensions.Options;
using NetTopologySuite.Index.HPRtree;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Net.WebRequestMethods;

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
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
        private readonly ZendeskOptions _zendeskOptions;
        private readonly string _actor;
        private readonly HttpClient _http;
        public ZendeskController(IMediator mediator, ICurrentUserService currentUserService,
            ILogger<ZendeskController> logger, IMessageBusService messageBusService,
            IOptions<AzureServiceBusOptions> azureServiceBusOptions,
            IOptions<ZendeskOptions> zendeskOptions
            )
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
            _logger = logger;
            _messageBusService = messageBusService;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _actor = $"{_currentUserService.UserId}:{_currentUserService.UserName}";
            _http = new HttpClient();
            _zendeskOptions = zendeskOptions.Value;
        }


        [HttpPost("Create")]
        public async Task<ActionResult<ApiResult>> Create([FromBody] ContactFormModel form, CancellationToken ct)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            try
            {
                var result = await CreateAsync(form, ct);
                if (!result.Success)
                {
                    _logger.LogWarning("Zendesk create failed: {Error}", result.Error);
                    return StatusCode(502, result); // Bad gateway to signal upstream failure
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Zendesk create exception");
                return StatusCode(500, new ApiResult() { Error = ex.Message, Success = false });
            }
        }

        private async Task<ApiResult> CreateAsync(ContactFormModel form, CancellationToken ct)
        {
            EnsureAuth();
            _http.BaseAddress = new Uri( _zendeskOptions.BaseUrl);
            var payload = BuildCreatePayload(form);

            using var request = new HttpRequestMessage(HttpMethod.Post, "api/v2/tickets.json")
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            };
            request.Headers.TryAddWithoutValidation("X-Request-Id", Guid.NewGuid().ToString());

            using var resp = await _http.SendAsync(request, ct);
            var body = await resp.Content.ReadAsStringAsync(ct);
            if (!resp.IsSuccessStatusCode)
            {
                return new ApiResult { Error = $"HTTP {(int)resp.StatusCode}: {body}" };
            }

            try
            {
                using var doc = JsonDocument.Parse(body);
                var id = doc.RootElement.GetProperty("ticket").GetProperty("id").GetInt64();
                return new ApiResult { Message = id.ToString(), Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Zendesk create exception");
                return new ApiResult() { Error = ex.Message, Success = false };
            }
        }


        private ZendeskTicketCreatePayload BuildCreatePayload(ContactFormModel form)
        {
            var requesterName = string.Join(' ', new[] { form.FirstName, form.MiddleName, form.LastName, form.Suffix }.Where(x => !string.IsNullOrWhiteSpace(x)));
            var subject = $"New Contact Form Submission – {form.Reason}";
            var description = $"Requester Name:{requesterName}\n Email Id: {form.Email} \nRole: {form.Role}\nReason: {form.Reason}\nPhone: {form.Phone}\nMessage:\n{form.Message}";
            var payload = new ZendeskTicketCreatePayload { ticket = new ZendeskTicketCreatePayload.Ticket { subject = subject, comment = new ZendeskTicketCreatePayload.Comment { body = description }, requester = new ZendeskTicketCreatePayload.Requester { name = requesterName, email = form.Email }, tags = BuildTags(form.Role, form.Reason), 
                custom_fields = new(), } }; // Optionally map reason/role to custom fields (IDs are configured in appsettings)

            return payload;
        }



        private void EnsureAuth()
        {
            // Zendesk API token auth uses Basic credentials with username "email/token" and password "{token}"
            var userPass = $"{_zendeskOptions.Email}/token:{_zendeskOptions.ApiToken}";
            var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes(userPass));
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", basic);
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        // Helpers to build tags and map routing
        private static List<string> BuildTags(UserRole role, string? reason)
        {
            var tags = new List<string> { "contact-form", role == UserRole.Consumer ? "role-consumer" : "role-broker" };
            if (!string.IsNullOrWhiteSpace(reason))
            {
                tags.Add("reason-" + SanitizeTag(reason));
            }
            return tags;
        }
        private static string SanitizeTag(string s)
        {
            // Lowercase, keep alphanumerics and spaces, then hyphen-join
            var cleaned = new string(s.ToLowerInvariant().Where(ch => char.IsLetterOrDigit(ch) || ch == ' ').ToArray());
            return string.Join('-', cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }
        //private long? MapGroupId(UserRole role, string? reason)
        //{
        //    if (_opts.GroupRouting is null || string.IsNullOrWhiteSpace(reason)) return null;
        //    return _opts.GroupRouting.TryGetValue(reason, out var gid) ? gid : null;
        //}
    }
}
