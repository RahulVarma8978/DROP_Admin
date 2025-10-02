using CPPA.SharedKernel.DTOs;
using CPPA.SharedKernel.DTOs.Zendesk;
using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CPPA.Infrastructure.Zendesk
{
    public class ZendeskService : IZendeskService
    {
        private readonly ZendeskOptions _zendeskOptions;
        private readonly ILogger<ZendeskService> _logger;
        private readonly HttpClient _http;

        public ZendeskService(IOptions<ZendeskOptions> zendeskOptions, ILogger<ZendeskService> logger)
        {
            _zendeskOptions = zendeskOptions.Value;
            _logger = logger;
            _http = new HttpClient { BaseAddress = new Uri(_zendeskOptions.BaseUrl) };
            EnsureAuth();
        }

        public async Task<ApiResult> CreateTicketAsync(ContactFormModel form, CancellationToken ct)
        {
            try
            {
                var payload = BuildCreatePayload(form);

                using var request = new HttpRequestMessage(HttpMethod.Post, "api/v2/tickets.json")
                {
                    Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
                };
                request.Headers.TryAddWithoutValidation("X-Request-Id", Guid.NewGuid().ToString());

                using var resp = await _http.SendAsync(request, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);

                if (!resp.IsSuccessStatusCode)
                    return new ApiResult { Error = $"HTTP {(int)resp.StatusCode}: {body}" };

                using var doc = JsonDocument.Parse(body);
                var id = doc.RootElement.GetProperty("ticket").GetProperty("id").GetInt64();

                return new ApiResult { Message = id.ToString(), Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Zendesk create exception");
                return new ApiResult { Error = ex.Message, Success = false };
            }
        }
        public async Task<ApiResult<string>> GetTicketStatusAsync(string ticketId, CancellationToken ct)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, $"api/v2/tickets/{ticketId}.json");
                request.Headers.TryAddWithoutValidation("X-Request-Id", Guid.NewGuid().ToString());

                using var resp = await _http.SendAsync(request, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);

                if (!resp.IsSuccessStatusCode)
                    return new ApiResult<string> { Error = $"HTTP {(int)resp.StatusCode}: {body}" };

                using var doc = JsonDocument.Parse(body);
                var ticketElement = doc.RootElement.GetProperty("ticket");

                // Get ticket_status if it exists, otherwise get status
                var ticketStatus = ticketElement.TryGetProperty("ticket_status", out var ticketStatusProp) && !ticketStatusProp.ValueKind.Equals(JsonValueKind.Null)
                    ? ticketStatusProp.GetString()
                    : ticketElement.GetProperty("status").GetString();

                return new ApiResult<string> { Data = ticketStatus, Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Zendesk get ticket exception for ticket {TicketId}", ticketId);
                return new ApiResult<string> { Error = ex.Message, Success = false };
            }
        }

        private void EnsureAuth()
        {
            var userPass = $"{_zendeskOptions.Email}/token:{_zendeskOptions.ApiToken}";
            var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes(userPass));

            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", basic);
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        private static ZendeskTicketCreatePayload BuildCreatePayload(ContactFormModel form)
        {
            var requesterName = string.Join(' ', new[] { form.FirstName, form.MiddleName, form.LastName, form.Suffix }.Where(x => !string.IsNullOrWhiteSpace(x)));
            var subject = $"New Contact Form Submission – {requesterName}";
            var description = $"Requester Name:{requesterName}\n Email Id: {form.Email} \nRole: {form.Role}\nReason: {form.Reason}\nPhone: {form.Phone}\nMessage:\n{form.Message}\nSubType:{form.Subtype}\nSourceOfOrigination:{form.SourceOfOrigination}";

            return new ZendeskTicketCreatePayload
            {
                ticket = new ZendeskTicketCreatePayload.Ticket
                {
                    subject = subject,
                    comment = new ZendeskTicketCreatePayload.Comment { body = description },
                    requester = new ZendeskTicketCreatePayload.Requester { name = requesterName, email = form.Email },
                    tags = BuildTags(form.Role, form.Reason),
                    subType =form.Subtype,
                    sourceOfOrigination = form.SourceOfOrigination,
                    custom_fields = new()
                }
            };
        }

        private static List<string> BuildTags(UserRole role, string? reason)
        {
            var tags = new List<string> { "contact-form", role == UserRole.Consumer ? "role-consumer" : "role-broker" };
            if (!string.IsNullOrWhiteSpace(reason))
                tags.Add("reason-" + SanitizeTag(reason));

            return tags;
        }

        private static string SanitizeTag(string s)
        {
            var cleaned = new string(s.ToLowerInvariant().Where(ch => char.IsLetterOrDigit(ch) || ch == ' ').ToArray());
            return string.Join('-', cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
