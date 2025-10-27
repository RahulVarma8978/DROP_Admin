using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CPPA.Infrastructure.MailChimp
{
    public class MailchimpService : IMailchimpService
    {
        private readonly HttpClient _httpClient;
        private readonly string _audienceId;
        private readonly string _apiKey;
        private readonly string _serverPrefix;

        public MailchimpService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["Mailchimp:ApiKey"];
            _serverPrefix = config["Mailchimp:ServerPrefix"];
            _audienceId = config["Mailchimp:AudienceId"];

            var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"anystring:{_apiKey}"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
            _httpClient.BaseAddress = new Uri($"https://{_serverPrefix}.api.mailchimp.com/3.0/");
        }

        public async Task<bool> AddSubscriberAsync(string email, string firstName, string lastName)
        {
            var payload = new
            {
                email_address = email,
                status = "subscribed",
                merge_fields = new
                {
                    FNAME = firstName,
                    LNAME = lastName
                }
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"lists/{_audienceId}/members", content);

            return response.IsSuccessStatusCode;
        }
    }
}
