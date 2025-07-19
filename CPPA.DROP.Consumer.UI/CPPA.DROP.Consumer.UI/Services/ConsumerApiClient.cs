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

namespace CPPA.DROP.Consumer.UI.Services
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
            var response = await client.PostAsJsonAsync("Consumer/CreateConsumerDropRequest", consumerDto);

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
            var response = await client.GetAsync($"Consumer/{consumerId}");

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
            var response = await client.PostAsJsonAsync("Consumer/getlist", request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<ConsumerReadDto>>();
            }

            throw new HttpRequestException($"Error getting consumers: {response.ReasonPhrase}");
        }

        public async Task<List<GetAllDataBrokersDto>> GetAllDataBrokersAsync(Guid requestId)
        {
            var client = _httpClientFactory.CreateClient("ConsumerApi");
            var response = await client.GetAsync($"Consumer/GetAllDataBrokers?requestId={requestId}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<GetAllDataBrokersDto>>() ?? new List<GetAllDataBrokersDto>();
            }

            throw new HttpRequestException($"Error getting data brokers: {response.ReasonPhrase}");
        }

        public async Task<string> UpdateExcludedBrokersAsync(UpdateExcludedBrokersRequestDto updateData)
        {
            var client = _httpClientFactory.CreateClient("ConsumerApi");
            var response = await client.PostAsJsonAsync("Consumer/UpdateExcludedBrokers", updateData);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            throw new HttpRequestException($"Error updating excluded brokers: {response.ReasonPhrase}");
        }

        public async Task<DropRequestReadDto?> GetDropRequestByConsumerGuidAsync(Guid consumerGuid)
        {
            var client = _httpClientFactory.CreateClient("ConsumerApi");
            var response = await client.GetAsync($"Consumer/GetDropRequestByConsumerGuid?consumerGuid={consumerGuid}");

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
            var response = await client.GetAsync($"Consumer/GetDropRequestSummary?consumerGuid={consumerGuid}");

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
            var response = await client.PostAsJsonAsync("Consumer/DropRequest", requestDto);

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
            var response = await client.PutAsJsonAsync("Consumer/DropRequest", requestDto);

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
        public async Task<Guid> PostConsumerFormAsync(ConsumerIdentityFormDto consumerIdentityFormDto)
        {
            try
            {
                // Map IDGraphForm to ConsumerCreateDto
                var consumerDto = MapIdConsumerFormToConsumerCreateDto(consumerIdentityFormDto);

                // Create consumer first
                var consumerGuid = await CreateConsumerAsync(consumerDto);

                // Create drop request
                var dropRequestDto = new DropRequestSubmitDto
                {
                    ConsumerGuid = consumerGuid,
                    IsAuthorizedAgent = consumerIdentityFormDto.AuthorizedAgent
                };

                var dropRequestResponse = await SubmitDropRequestAsync(dropRequestDto);
                if (string.IsNullOrWhiteSpace(dropRequestResponse))
                {
                    throw new HttpRequestException("Empty response from drop request creation");
                }
                // Parse the response to extract the RequestId
                try
                {
                    var responseObj = JsonConvert.DeserializeObject<dynamic>(dropRequestResponse);
                    if (responseObj?.RequestId != null)
                    {
                        var requestId = Guid.Parse(responseObj.RequestId.ToString());
                        return requestId; // Return the actual DropRequest ID
                    }
                    else
                    {
                        var dropRequest = await GetDropRequestByConsumerGuidAsync(consumerGuid);
                        if (dropRequest != null)
                        {
                            return dropRequest.Id;
                        }
                        throw new HttpRequestException("Could not retrieve drop request ID");
                    }
                }
                catch (JsonException ex)
                {
                    throw new HttpRequestException($"Invalid JSON response from drop request: {dropRequestResponse}. Error: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error posting Drop Request form: {ex.Message}");
            }
        }
        public async Task<ConsumerIdentityFormDto?> UpdateDropRequestConsumerInfoAsync(ConsumerIdentityFormDto consumerIdentityFormDto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ConsumerApi");
                var response = await client.PostAsJsonAsync("Consumer/UpdateDropRequestConsumerInfo", consumerIdentityFormDto);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    if (string.IsNullOrEmpty(result))
                    {
                        return null;
                    }
                    else
                    {
                        // Return the updated ConsumerIdentityFormDto
                        return await response.Content.ReadFromJsonAsync<ConsumerIdentityFormDto>();
                    }
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorResult = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"Consumer identity save validation failed: {errorResult}");
                }

                throw new HttpRequestException($"Error saving consumer identity: {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error saving consumer identity: {ex.Message}");
            }
        }

        private ConsumerCreateDto MapIdConsumerFormToConsumerCreateDto(ConsumerIdentityFormDto form)
        {
            var dto = new ConsumerCreateDto
            {
                Id = form.ConsumerGuid,
                IsAuthorizedAgent = form.AuthorizedAgent,
                DateOfBirth = form.DateOfBirth != default ? form.DateOfBirth : string.Empty,
                Names = form.Names.Select(n => new ConsumerNameDto
                {
                    FirstName = n.FirstName,
                    LastName = n.LastName,
                    MiddleName = n.MiddleName,
                    Suffix = n.Suffix
                }).ToList(),
                Emails = form.EmailAddresses.Select(e => new ConsumerEmailDto { Email = e.Email }).ToList(),
                Phones = form.PhoneNumbers.Select(p => new ConsumerPhoneDto { PhoneNumber = p.PhoneNumber }).ToList(),
                Devices = form.DeviceIdentifiers.Select(d => new ConsumerDeviceDto { DeviceIdentifier = d.DeviceIdentifier }).ToList(),
                ZipCodes = form.ZipCodes.Select(z => new ConsumerZipCodeDto { ZipCode = z.ZipCode }).ToList()
            };

            if (form.AuthorizedAgent && form.Agents != null && form.Agents.RelationshipToIndividualId != Guid.Empty)
            {
                dto.Agents = new ConsumerAgentDto
                {
                    RelationshipToIndividualId = form.Agents!.RelationshipToIndividualId,
                    BusinessName = form.Agents!.BusinessName
                };
            }
            return dto;
        }

    }
}