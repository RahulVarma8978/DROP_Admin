using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Consumer;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Results;
using Newtonsoft.Json;

namespace CPPA.DROP.Consumers.Services
{
    public class ConsumerApiClient
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ConsumerApiClient(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<Guid> CreateConsumerAsync(ConsumerCreateDto consumerDto)
        {
            var client = _httpClientFactory.CreateClient("ConsumerApi");
            var response = await client.PostAsJsonAsync("api/Consumer/CreateConsumer", consumerDto);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();

                // Debug: Log what we actually received
                Console.WriteLine($"Response Content: '{responseContent}'");

                if (string.IsNullOrWhiteSpace(responseContent))
                {
                    throw new HttpRequestException("Empty response from server");
                }
                // Try to parse as Guid directly from string
                if (Guid.TryParse(responseContent.Trim('"'), out Guid parsedGuid))
                {
                    return parsedGuid;
                }
                // If that fails, try JSON deserialization
                try
                {
                    return JsonConvert.DeserializeObject<Guid>(responseContent);
                }
                catch (JsonException ex)
                {
                    throw new HttpRequestException($"Invalid JSON response: {responseContent}. Error: {ex.Message}");
                }
            }

            throw new HttpRequestException($"Error creating consumer: {response.ReasonPhrase}");
        }

        public async Task<ConsumerReadDto?> GetConsumerByIdAsync(Guid consumerId)
        {
            var client = _httpClientFactory.CreateClient("ConsumerApi");
            var response = await client.GetAsync($"api/Consumer/{consumerId}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }
                else
                {
                    // Deserialize from the original response content stream (safe and efficient)
                    return await response.Content.ReadFromJsonAsync<ConsumerReadDto>();
                }
            }
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
            throw new HttpRequestException($"Error getting consumer: {response.ReasonPhrase}");
        }
        public async Task<List<ConsumerReadDto>> GetConsumersAsync(ConsumerListRequestDto request)
        {
            var client = _httpClientFactory.CreateClient("ConsumerApi");
            var response = await client.PostAsJsonAsync("api/Consumer/getlist", request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<ConsumerReadDto>>();
            }

            throw new HttpRequestException($"Error getting consumers: {response.ReasonPhrase}");
        }

        public async Task<List<GetAllDataBrokersDto>> GetAllDataBrokersAsync(Guid requestId)
        {
            var client = _httpClientFactory.CreateClient("ConsumerApi");
            var response = await client.GetAsync($"api/Consumer/GetAllDataBrokers?requestId={requestId}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<GetAllDataBrokersDto>>() ?? new List<GetAllDataBrokersDto>();
            }

            throw new HttpRequestException($"Error getting data brokers: {response.ReasonPhrase}");
        }

        public async Task<string> UpdateExcludedBrokersAsync(UpdateExcludedBrokersRequestDto updateData)
        {
            var client = _httpClientFactory.CreateClient("ConsumerApi");
            var response = await client.PutAsJsonAsync("api/Consumer/UpdateExcludedBrokers", updateData);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            throw new HttpRequestException($"Error updating excluded brokers: {response.ReasonPhrase}");
        }

        public async Task<DropRequestReadDto?> GetDropRequestByConsumerGuidAsync(Guid consumerGuid)
        {
            var client = _httpClientFactory.CreateClient("ConsumerApi");
            var response = await client.GetAsync($"api/Consumer/GetDropRequestByConsumerGuid?consumerGuid={consumerGuid}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }
                else
                {
                    return await response.Content.ReadFromJsonAsync<DropRequestReadDto>();
                }
            }
            if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
            {
                return null;
            }
            throw new HttpRequestException($"Error getting drop request: {response.ReasonPhrase}");
        }

        public async Task<DropRequestSummaryDto?> GetDropRequestSummaryAsync(Guid consumerGuid)
        {
            var client = _httpClientFactory.CreateClient("ConsumerApi");
            var response = await client.GetAsync($"api/Consumer/GetDropRequestSummary?consumerGuid={consumerGuid}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }
                else
                {
                    return await response.Content.ReadFromJsonAsync<DropRequestSummaryDto>();
                }
            }
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
            throw new HttpRequestException($"Error getting drop request summary: {response.ReasonPhrase}");
        }
        public async Task<string> SubmitDropRequestAsync(DropRequestSubmitDto requestDto)
        {
            var client = _httpClientFactory.CreateClient("ConsumerApi");
            var response = await client.PostAsJsonAsync("api/Consumer/DropRequest", requestDto);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                var errorResult = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Drop request validation failed: {errorResult}");
            }

            throw new HttpRequestException($"Error submitting drop request: {response.ReasonPhrase}");
        }

        public async Task<string> UpdateDropRequestAsync(DropRequestUpdateDto requestDto)
        {
            var client = _httpClientFactory.CreateClient("ConsumerApi");
            var response = await client.PutAsJsonAsync("api/Consumer/DropRequest", requestDto);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                var errorResult = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Drop request validation failed: {errorResult}");
            }

            throw new HttpRequestException($"Error updating drop request: {response.ReasonPhrase}");
        }
    }
}
