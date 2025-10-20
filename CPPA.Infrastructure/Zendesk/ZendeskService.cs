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
        private const long SourceOfOriginationFieldId = 39188796537627;
        private const long SubtypeFieldId = 39188731346331;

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
        public async Task<ApiResult<ZendeskAppealStatus>> GetTicketStatusAsync(string ticketId, CancellationToken ct)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, $"api/v2/tickets/{ticketId}.json");
                request.Headers.TryAddWithoutValidation("X-Request-Id", Guid.NewGuid().ToString());

                using var resp = await _http.SendAsync(request, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);

                if (!resp.IsSuccessStatusCode)
                    return new ApiResult<ZendeskAppealStatus> { Error = $"HTTP {(int)resp.StatusCode}: {body}" };

                using var doc = JsonDocument.Parse(body);
                var ticketElement = doc.RootElement.GetProperty("ticket");

                // Get custom_status_id from the ticket
                if (ticketElement.TryGetProperty("custom_status_id", out var customStatusProp) &&
                    customStatusProp.ValueKind != JsonValueKind.Null)
                {
                    var customStatusId = customStatusProp.GetInt64();
                    var appealStatus = MapCustomStatusToAppealStatus(customStatusId);

                    // If it's a recognized appeal status, return it
                    if (appealStatus.HasValue)
                    {
                        return new ApiResult<ZendeskAppealStatus> { Data = appealStatus.Value, Success = true };
                    }

                    // If it's not an appeal status, return success but indicate no action needed
                    return new ApiResult<ZendeskAppealStatus> { Error = "Ticket has non-appeal status, no action needed", Success = false };
                }

                // If no custom_status_id found, return error
                return new ApiResult<ZendeskAppealStatus> { Error = "No custom_status_id found in ticket", Success = false };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Zendesk get ticket exception for ticket {TicketId}", ticketId);
                return new ApiResult<ZendeskAppealStatus> { Error = ex.Message, Success = false };
            }
        }
        public async Task<ApiResult<TicketStatisticsDto>> GetTicketStatisticsAsync(CancellationToken ct)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, "api/v2/search.json?query=type:ticket");
                request.Headers.TryAddWithoutValidation("X-Request-Id", Guid.NewGuid().ToString());

                using var resp = await _http.SendAsync(request, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);

                if (!resp.IsSuccessStatusCode)
                    return new ApiResult<TicketStatisticsDto> { Error = $"HTTP {(int)resp.StatusCode}: {body}" };

                using var doc = JsonDocument.Parse(body);
                var results = doc.RootElement.GetProperty("results");

                var statistics = new TicketStatisticsDto
                {
                    TotalTickets = results.GetArrayLength()
                };

                foreach (var ticket in results.EnumerateArray())
                {
                    if (ticket.TryGetProperty("status", out var status))
                    {
                        var statusValue = status.GetString()?.ToLower();
                        switch (statusValue)
                        {
                            case "open":
                                statistics.OpenTickets++;
                                break;
                            case "pending":
                                statistics.PendingTickets++;
                                break;
                            case "solved":
                                statistics.SolvedTickets++;
                                break;
                            case "closed":
                                statistics.ClosedTickets++;
                                break;
                            case "new":
                                statistics.NewTickets++;
                                break;
                        }
                    }

                    if (ticket.TryGetProperty("priority", out var priority))
                    {
                        var priorityValue = priority.GetString()?.ToLower();
                        switch (priorityValue)
                        {
                            case "high":
                                statistics.HighPriorityTickets++;
                                break;
                            case "urgent":
                                statistics.UrgentPriorityTickets++;
                                break;
                        }
                    }
                }

                return new ApiResult<TicketStatisticsDto> { Data = statistics, Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Zendesk get ticket statistics exception");
                return new ApiResult<TicketStatisticsDto> { Error = ex.Message, Success = false };
            }
        }
        public async Task<ApiResult<int>> GetUnassignedTicketsCountAsync(CancellationToken ct)
        {
            try
            {
                // Search for tickets where assignee_id is null (unassigned)
                using var request = new HttpRequestMessage(HttpMethod.Get, "api/v2/search.json?query=type:ticket assignee:none");
                request.Headers.TryAddWithoutValidation("X-Request-Id", Guid.NewGuid().ToString());

                using var resp = await _http.SendAsync(request, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);

                if (!resp.IsSuccessStatusCode)
                    return new ApiResult<int> { Error = $"HTTP {(int)resp.StatusCode}: {body}" };

                using var doc = JsonDocument.Parse(body);
                var results = doc.RootElement.GetProperty("results");

                // Count tickets where assignee_id is null
                var unassignedCount = 0;
                foreach (var ticket in results.EnumerateArray())
                {
                    if (ticket.TryGetProperty("assignee_id", out var assigneeId))
                    {
                        if (assigneeId.ValueKind == JsonValueKind.Null)
                        {
                            unassignedCount++;
                        }
                    }
                    else
                    {
                        // If assignee_id property doesn't exist, count it as unassigned
                        unassignedCount++;
                    }
                }

                return new ApiResult<int> { Data = unassignedCount, Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Zendesk get unassigned tickets count exception");
                return new ApiResult<int> { Error = ex.Message, Success = false };
            }
        }
        public async Task<ApiResult<List<ZendeskTicketDto>>> GetUnassignedTicketsAsync(CancellationToken ct)
        {
            try
            {
                // Search for tickets where assignee_id is null (unassigned)
                using var request = new HttpRequestMessage(HttpMethod.Get, "api/v2/search.json?query=type:ticket assignee:none");
                request.Headers.TryAddWithoutValidation("X-Request-Id", Guid.NewGuid().ToString());

                using var resp = await _http.SendAsync(request, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);

                if (!resp.IsSuccessStatusCode)
                    return new ApiResult<List<ZendeskTicketDto>> { Error = $"HTTP {(int)resp.StatusCode}: {body}" };

                using var doc = JsonDocument.Parse(body);
                var results = doc.RootElement.GetProperty("results");

                var tickets = new List<ZendeskTicketDto>();

                foreach (var ticket in results.EnumerateArray())
                {
                    var ticketDto = new ZendeskTicketDto
                    {
                        id = ticket.TryGetProperty("id", out var id) ? id.GetInt64() : 0,
                        url = ticket.TryGetProperty("url", out var url) ? url.GetString() : null,
                        external_id = ticket.TryGetProperty("external_id", out var extId) && extId.ValueKind != JsonValueKind.Null ? extId.GetString() : null,
                        subject = ticket.TryGetProperty("subject", out var subject) ? subject.GetString() : null,
                        description = ticket.TryGetProperty("description", out var desc) ? desc.GetString() : null,
                        priority = ticket.TryGetProperty("priority", out var priority) && priority.ValueKind != JsonValueKind.Null ? priority.GetString() : null,
                        status = ticket.TryGetProperty("status", out var status) ? status.GetString() : null,
                        requester_id = ticket.TryGetProperty("requester_id", out var reqId) && reqId.ValueKind != JsonValueKind.Null ? reqId.GetInt64() : null,
                        submitter_id = ticket.TryGetProperty("submitter_id", out var subId) && subId.ValueKind != JsonValueKind.Null ? subId.GetInt64() : null,
                        assignee_id = ticket.TryGetProperty("assignee_id", out var assigneeId) && assigneeId.ValueKind != JsonValueKind.Null ? assigneeId.GetInt64() : null,
                        organization_id = ticket.TryGetProperty("organization_id", out var orgId) && orgId.ValueKind != JsonValueKind.Null ? orgId.GetInt64() : null,
                        group_id = ticket.TryGetProperty("group_id", out var groupId) && groupId.ValueKind != JsonValueKind.Null ? groupId.GetInt64() : null,
                        created_at = ticket.TryGetProperty("created_at", out var createdAt) ? createdAt.GetDateTime() : DateTime.MinValue,
                        updated_at = ticket.TryGetProperty("updated_at", out var updatedAt) ? updatedAt.GetDateTime() : DateTime.MinValue,
                        custom_status_id = ticket.TryGetProperty("custom_status_id", out var customStatusId) && customStatusId.ValueKind != JsonValueKind.Null ? customStatusId.GetInt64() : null,
                        tags = new List<string>()
                    };

                    // Parse tags
                    if (ticket.TryGetProperty("tags", out var tags) && tags.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var tag in tags.EnumerateArray())
                        {
                            ticketDto.tags.Add(tag.GetString() ?? string.Empty);
                        }
                    }

                    // Parse custom fields to extract SourceOfOrigination and Subtype
                    if (ticket.TryGetProperty("custom_fields", out var customFields) && customFields.ValueKind == JsonValueKind.Array)
                    {
                        var customFieldsList = new List<ZendeskTicketDto.CustomField>();
                        foreach (var field in customFields.EnumerateArray())
                        {
                            var fieldId = field.TryGetProperty("id", out var fid) ? fid.GetInt64() : 0;
                            var fieldValue = field.TryGetProperty("value", out var fval) && fval.ValueKind != JsonValueKind.Null ? fval.GetString() : null;

                            customFieldsList.Add(new ZendeskTicketDto.CustomField { id = fieldId, value = fieldValue });

                            // Extract SourceOfOrigination and Subtype
                            if (fieldId == SourceOfOriginationFieldId)
                            {
                                ticketDto.SourceOfOrigination = fieldValue;
                            }
                            else if (fieldId == SubtypeFieldId)
                            {
                                ticketDto.Subtype = fieldValue;
                            }
                        }
                        ticketDto.custom_fields = customFieldsList;
                    }

                    tickets.Add(ticketDto);
                }

                return new ApiResult<List<ZendeskTicketDto>> { Data = tickets, Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Zendesk get unassigned tickets exception");
                return new ApiResult<List<ZendeskTicketDto>> { Error = ex.Message, Success = false };
            }
        }
        private static ZendeskAppealStatus? MapCustomStatusToAppealStatus(long customStatusId)
        {
            return customStatusId switch
            {
                ZendeskCustomStatusIds.AppealApproved => ZendeskAppealStatus.AppealApproved,
                ZendeskCustomStatusIds.AppealRejected => ZendeskAppealStatus.AppealRejected,
                _ => null // Ignore other statuses, don't throw exception
            };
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
            var description = $"Requester Name:{requesterName}\n Email Id: {form.Email} \nRole: {form.Role}\nReason: {form.Reason}\nPhone: {form.Phone}\nMessage:\n{form.Message}\nSubType: {form.Subtype}\nSourceOfOrigination: {form.SourceOfOrigination}";
            var subType = form.Subtype;
            var sourceOfOrigination = form.SourceOfOrigination;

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
                    custom_fields = new List<ZendeskTicketCreatePayload.CustomField>
                        {
                            new ZendeskTicketCreatePayload.CustomField 
                            { id = SubtypeFieldId, value = subType },
                            new ZendeskTicketCreatePayload.CustomField 
                            { id = SourceOfOriginationFieldId, value = sourceOfOrigination }
                        }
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
