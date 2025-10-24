using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Azure;
using CPPA.Domain.Entities.Consumer;
using CPPA.Infrastructure.Identity;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Requests;
using CPPA.SharedKernel.Results;
using Microsoft.AspNetCore.Components.Authorization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CPPA.DROP.Consumer.UI.Services
{
    public class ConsumerApiClient(IHttpClientFactory httpClientFactory, TokenHolder tokenHolder, AuthenticationStateProvider authenticationStateProvider, IConfiguration configuration, ILogger<ConsumerApiClient> logger) : ApiService(httpClientFactory, tokenHolder, authenticationStateProvider, configuration, logger)
    {
        public async Task<Guid> CreateConsumerWithDropRequestAsync(ConsumerIdentityFormDto consumerIdentityFormDto)
        {
            try
            {
                // Map ConsumerIdentityFormDto to ConsumerCreateDto with automatic drop request creation
                var consumerDto = MapConsumerFormToCreateDto(consumerIdentityFormDto);

                // Create consumer and drop request in one call
                var dropRequestId = await CreateConsumerDropRequest(consumerDto);
                

                return dropRequestId;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException(ex.Message);
            }
        }
        private async Task<Guid> CreateConsumerDropRequest(ConsumerCreateDto consumerDto)
        {
            //var client = _httpClientFactory.CreateClient("ConsumerApi");
            //var response = await client.PostAsJsonAsync("Consumer/CreateConsumerDropRequest", consumerDto);

            var response = await SendRequestAsync(HttpMethod.Post, "Consumer/CreateConsumerDropRequest", consumerDto);  

            var responseContent = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(responseContent))
                {
                    throw new HttpRequestException("Empty response from server");
                }
                //Try to parse as Guid directly from string
                if (Guid.TryParse(responseContent.Trim('"'), out Guid parsedGuid))
                {
                    return parsedGuid;
                }
            
              if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    var errorResult = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException(errorResult);
                }
                // If that fails, try JSON deserialization
                try
                {
                    return JsonConvert.DeserializeObject<Guid>(responseContent);
                }
                catch (System.Text.Json.JsonException ex)
                {
                    throw new HttpRequestException($"Invalid JSON response: {responseContent}. Error: {ex.Message}");
                }
  
            throw new HttpRequestException($"Error creating drop request: {response.ReasonPhrase}");
        }
        
        public async Task<ConsumerReadDto?> GetConsumerByIdAsync(Guid consumerId)
        {
            //var client = _httpClientFactory.CreateClient("ConsumerApi");
            //var response = await client.GetAsync($"Consumer/{consumerId}");

            var response = await SendRequestAsync<string>(HttpMethod.Get, $"Consumer/{consumerId}", null);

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
            //var client = _httpClientFactory.CreateClient("ConsumerApi");
            //var response = await client.PostAsJsonAsync("Consumer/getlist", request);

            var response = await SendRequestAsync(HttpMethod.Post, "Consumer/getlist", request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<ConsumerReadDto>>();
            }

            throw new HttpRequestException($"Error getting consumers: {response.ReasonPhrase}");
        }

        public async Task<List<GetAllDataBrokersDto>> GetAllDataBrokersAsync(Guid requestId)
        {
            //var client = _httpClientFactory.CreateClient("ConsumerApi");
            //var response = await client.GetAsync($"Consumer/GetAllDataBrokers?requestId={requestId}");

            var response = await SendRequestAsync<string>(HttpMethod.Get, $"Consumer/GetAllDataBrokers?requestId={requestId}", null);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<GetAllDataBrokersDto>>() ?? new List<GetAllDataBrokersDto>();
            }

            throw new HttpRequestException($"Error getting data brokers: {response.ReasonPhrase}");
        }

        public async Task<string> UpdateExcludedBrokersAsync(UpdateExcludedBrokersRequestDto updateData)
        {
            //var client = _httpClientFactory.CreateClient("ConsumerApi");
            //var response = await client.PostAsJsonAsync("Consumer/UpdateExcludedBrokers", updateData);

            var response = await SendRequestAsync(HttpMethod.Post, "Consumer/UpdateExcludedBrokers", updateData);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            throw new HttpRequestException($"Error updating excluded brokers: {response.ReasonPhrase}");
        }

        public async Task<(DropRequestReadDto? DropRequest, int TotalCount)> GetDropRequestByConsumerGuidAsync(Guid consumerGuid)
        {
            //var client = _httpClientFactory.CreateClient("ConsumerApi");
            //var response = await client.GetAsync($"Consumer/GetDropRequestByConsumerGuid?consumerGuid={consumerGuid}");

            var response = await SendRequestAsync<string>(HttpMethod.Get, $"Consumer/GetDropRequestByConsumerGuid?consumerGuid={consumerGuid}", null);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrEmpty(result))
                {
                    return (null, 0);
                }
                else
                {
                    try
                    {
                        // Try to deserialize as the new format with DropRequest and TotalCount
                        var jsonString = await response.Content.ReadAsStringAsync();
                        var apiResponse = JObject.Parse(jsonString);

                        if (apiResponse["dropRequest"] != null)
                        {
                            var dropRequest = apiResponse["dropRequest"].ToObject<DropRequestReadDto>();
                            var totalCount = apiResponse["totalCount"]?.Value<int>() ?? 1;
                            return (dropRequest, totalCount);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deserializing new format: {ex.Message}");
                        // Fallback: try to deserialize as direct DropRequestReadDto (old format)
                        try
                        {
                            var dropRequest = await response.Content.ReadFromJsonAsync<DropRequestReadDto>();
                            return (dropRequest, 1); // Assume count of 1 for backward compatibility
                        }
                        catch (Exception fallbackEx)
                        {
                            Console.WriteLine($"Error deserializing fallback format: {fallbackEx.Message}");
                            throw;
                        }
                    }
                }
            }
            if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
            {
                return (null, 0);
            }
            throw new HttpRequestException($"Error getting drop request: {response.ReasonPhrase}");
        }

        public async Task<DropRequestSummaryDto?> GetDropRequestSummaryAsync(Guid consumerGuid)
        {
            //var client = _httpClientFactory.CreateClient("ConsumerApi");
            //var response = await client.GetAsync($"Consumer/GetDropRequestSummary?consumerGuid={consumerGuid}");

            var response = await SendRequestAsync<string>(HttpMethod.Get, $"Consumer/GetDropRequestSummary?consumerGuid={consumerGuid}", null);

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
        //public async Task<string> SubmitDropRequestAsync(DropRequestSubmitDto requestDto)
        //{
        //    var client = _httpClientFactory.CreateClient("ConsumerApi");
        //    var response = await client.PostAsJsonAsync("Consumer/DropRequest", requestDto);

        //    if (response.IsSuccessStatusCode)
        //    {
        //        var result = await response.Content.ReadAsStringAsync();
        //        return result;
        //    }

        //    if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        //    {
        //        var errorResult = await response.Content.ReadAsStringAsync();
        //        throw new HttpRequestException($"Drop request validation failed: {errorResult}");
        //    }

        //    throw new HttpRequestException($"Error submitting drop request: {response.ReasonPhrase}");
        //}

        public async Task<string> CancelDropRequest(DropRequestUpdateDto requestDto)
        {
            //var client = _httpClientFactory.CreateClient("ConsumerApi");
            //var response = await client.PutAsJsonAsync("Consumer/CancelDropRequest", requestDto);

            var response = await SendRequestAsync(HttpMethod.Put, "Consumer/CancelDropRequest", requestDto);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                var errorResult = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException(errorResult);
            }

            throw new HttpRequestException($"Error updating drop request: {response.ReasonPhrase}");
        }
        
        public async Task<ConsumerIdentityFormDto?> PostConsumerProfile(ConsumerIdentityFormDto consumerIdentityFormDto)
        {
            try
            {
                //var client = _httpClientFactory.CreateClient("ConsumerApi");
                //var response = await client.PostAsJsonAsync("Consumer/PostConsumerProfile", consumerIdentityFormDto);

                var response = await SendRequestAsync(HttpMethod.Post, "Consumer/PostConsumerProfile", consumerIdentityFormDto);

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
        public async Task<List<DropRequestStatusDto>> GetDataBrokerStatusAsync(Guid dropRequestId)
        {
            try
            {
                //var client = _httpClientFactory.CreateClient("ConsumerApi");
                //var response = await client.GetAsync($"Consumer/GetDataBrokerStatus/{dropRequestId}");

                var response = await SendRequestAsync<string>(HttpMethod.Get, $"Consumer/GetDataBrokerStatus/{dropRequestId}", null);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    if (string.IsNullOrEmpty(result))
                    {
                        return new List<DropRequestStatusDto>();
                    }
                    else
                    {
                        return await response.Content.ReadFromJsonAsync<List<DropRequestStatusDto>>() ?? new List<DropRequestStatusDto>();
                    }
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return new List<DropRequestStatusDto>();
                }

                throw new HttpRequestException($"Error getting data broker status: {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error getting data broker status: {ex.Message}");
            }
        }
        public async Task<Guid?> CreateComplaintAsync(ComplaintDto complaintDto)
        {
            try
            {
                //var client = _httpClientFactory.CreateClient("ConsumerApi");
              
                //var response = await client.PostAsJsonAsync("Consumer/CreateComplaint", complaintDto);

                var response = await SendRequestAsync(HttpMethod.Post, "Consumer/CreateComplaint", complaintDto);

                if (response.IsSuccessStatusCode)
                {
                    var resultContent = await response.Content.ReadAsStringAsync();
                    if (string.IsNullOrWhiteSpace(resultContent))
                    {
                        return null;
                    }

                    var responseObject = await response.Content.ReadFromJsonAsync<ComplaintDto>();
                    return responseObject?.ConsumerGuId;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorResult = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"Complaint creation failed: {errorResult}");
                }

                throw new HttpRequestException($"Error creating complaint: {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error creating complaint: {ex.Message}");
            }
        }
        public async Task<ComplaintDto?> GetComplaintsByConsumerGuidAsync(Guid consumerGuid)
        {
            try
            {
                //var client = _httpClientFactory.CreateClient("ConsumerApi");
                //var response = await client.GetAsync($"Consumer/GetComplaintsByConsumerGuid?consumerGuid={consumerGuid}");

                var response = await SendRequestAsync<string>(HttpMethod.Get, $"Consumer/GetComplaintsByConsumerGuid?consumerGuid={consumerGuid}", null);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    if (string.IsNullOrEmpty(result))
                    {
                        return null;
                    }
                    else
                    {
                        return await response.Content.ReadFromJsonAsync<ComplaintDto>();
                    }
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }

                throw new HttpRequestException($"Error getting complaints: {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error getting complaints: {ex.Message}");
            }
        }
        public async Task<object?> SyncComplaintStatusWithZendeskAsync(Guid complaintId)
        {
            try
            {
                var response = await SendRequestAsync<string>(HttpMethod.Put, $"Consumer/SyncComplaintStatusWithZendesk?complaintId={complaintId}", null);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    if (!string.IsNullOrEmpty(result))
                    {
                        return await response.Content.ReadFromJsonAsync<object>();
                    }
                }

                throw new HttpRequestException($"Error syncing complaint status: {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error syncing complaint status: {ex.Message}");
            }
        }
        public async Task<DataBrokerDeletionStatusCountDto> GetDataBrokerDeletionStatuses(Guid requestId, CancellationToken cancellationToken = default)
        {
            //var client = _httpClientFactory.CreateClient("ConsumerApi");

            // Call the API (notice the query string parameter for requestId)
            //var response = await client.GetAsync($"Consumer/GetDataBrokerDeletionStatuses?requestId={requestId}", cancellationToken);

            var response = await SendRequestAsync<string>(HttpMethod.Get, $"Consumer/GetDataBrokerDeletionStatuses?requestId={requestId}", null);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<DataBrokerDeletionStatusCountDto>(cancellationToken: cancellationToken);
                return result!;
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                var errorResult = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new HttpRequestException(errorResult);
            }

            throw new HttpRequestException($"Error fetching data broker deletion statuses: {response.ReasonPhrase}");
        }
        public async Task<DropRequestReadDto?> GetDropRequestInfoAsync(Guid dropRequestId)
        {
            try
            {
                var response = await SendRequestAsync<string>(HttpMethod.Get, $"Consumer/GetDropRequestInfo/{dropRequestId}", null);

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

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }

                throw new HttpRequestException($"Error getting drop request info: {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error getting drop request info: {ex.Message}");
            }
        }
        public async Task<List<CountryListDto>> GetCountryListDataAsync()
        {
            var response = await SendRequestAsync<object>(
                HttpMethod.Get,"Country/List",
                null);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<CountryListDto>>();
            }

            throw new HttpRequestException($"Error getting country list data: {response.ReasonPhrase}");
        }



        public async Task<bool> UpdateConsumerNameDeletionStatus(Guid nameId, Guid deletionStatusId)
        {
            return await UpdateDeletionStatus(nameId, deletionStatusId, "NAME");
        }

        public async Task<bool> UpdateConsumerEmailDeletionStatus(Guid emailId, Guid deletionStatusId)
        {
            return await UpdateDeletionStatus(emailId, deletionStatusId, "EMAIL");
        }

        public async Task<bool> UpdateConsumerPhoneDeletionStatus(Guid phoneId, Guid deletionStatusId)
        {
            return await UpdateDeletionStatus(phoneId, deletionStatusId, "PHONE");
        }

        public async Task<bool> UpdateConsumerZipCodeDeletionStatus(Guid zipCodeId, Guid deletionStatusId)
        {
            return await UpdateDeletionStatus(zipCodeId, deletionStatusId, "ZIPCODE");
        }

        public async Task<bool> UpdateConsumerMAIDDeletionStatus(Guid maidId, Guid deletionStatusId)
        {
            return await UpdateDeletionStatus(maidId, deletionStatusId, "MAID");
        }

        public async Task<bool> UpdateConsumerTVIDDeletionStatus(Guid tvidId, Guid deletionStatusId)
        {
            return await UpdateDeletionStatus(tvidId, deletionStatusId, "TVID");
        }

        public async Task<bool> UpdateConsumerVINDeletionStatus(Guid vinId, Guid deletionStatusId)
        {
            return await UpdateDeletionStatus(vinId, deletionStatusId, "VIN");
        }

        private async Task<bool> UpdateDeletionStatus(Guid itemId, Guid deletionStatusId, string entityType)
        {
            try
            {
                
                var request = new UpdateDeletionStatusRequest
                {
                    ItemId = itemId,
                    DeletionStatusId = deletionStatusId,
                    EntityType = entityType
                };

                //var client = _httpClientFactory.CreateClient("ConsumerApi");
                //var response = await client.PutAsJsonAsync("Consumer/UpdateDeletionStatus", request);

                var response = await SendRequestAsync(HttpMethod.Put, "Consumer/UpdateDeletionStatus", request);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error updating deletion status: {ex.Message}");
            }
        }
        public async Task<bool> UpdateDropRequestFeedbackAsync(DropRequestFeedbackUpdateDto feedbackUpdate)
        {
            try
            {
            //    var client = _httpClientFactory.CreateClient("ConsumerApi");
            //    var response = await client.PutAsJsonAsync("Consumer/UpdateDropRequestFeedback", feedbackUpdate);

                var response = await SendRequestAsync(HttpMethod.Put, "Consumer/UpdateDropRequestFeedback", feedbackUpdate);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorResult = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"Drop request feedback update failed: {errorResult}");
                }

                throw new HttpRequestException($"Error updating drop request feedback: {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error updating drop request feedback: {ex.Message}");
            }
        }
        public async Task<Guid?> CreateSubscriptionEmailAsync(SubscriptionemailDTO subscriptionEmailDto)
        {
            try
            {
                var response = await SendRequestAsync(HttpMethod.Post, "Consumer/CreateSubscriptionEmail", subscriptionEmailDto);

                if (response.IsSuccessStatusCode)
                {
                    var resultContent = await response.Content.ReadAsStringAsync();
                    if (string.IsNullOrWhiteSpace(resultContent))
                    {
                        return null;
                    }

                    try
                    {
                        var jsonResponse = JObject.Parse(resultContent);
                        if (jsonResponse["subscriptionEmailId"] != null)
                        {
                            return jsonResponse["subscriptionEmailId"].ToObject<Guid>();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error parsing subscription email response: {ex.Message}");
                    }
                    return null;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorResult = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"Subscription email creation failed: {errorResult}");
                }

                throw new HttpRequestException($"Error creating subscription email: {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error creating subscription email: {ex.Message}");
            }
        }
        private ConsumerCreateDto MapConsumerFormToCreateDto(ConsumerIdentityFormDto form)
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
                Phones = form.PhoneNumbers.Select(p => new ConsumerPhoneDto { PhoneNumber = p.PhoneNumber,PhoneCode=p.PhoneCode }).ToList(),
                Devices = form.DeviceIdentifiers.Select(d => new ConsumerDeviceDto { DeviceIdentifier = d.DeviceIdentifier }).ToList(),
                MAIDs = form.MAIDs.Select(m => new ConsumerMAIDDto { MAID = m.MAID }).ToList(),
                TVIDs = form.TVIDs.Select(t => new ConsumerTVIDDto { TVID = t.TVID }).ToList(),
                VINs = form.VINs.Select(v => new ConsumerVINDto { VIN = v.VIN }).ToList(),
                ZipCodes = form.ZipCodes.Select(z => new ConsumerZipCodeDto { ZipCode = z.ZipCode }).ToList(),
                DropRequests = new List<DropRequestCreateDto>
                {
                    new DropRequestCreateDto
                    {
                        DropRequestId = Guid.NewGuid(),
                        ConsumerGuid = form.ConsumerGuid,
                        DropRequestStatusId = Guid.Empty,
                        SubmittedByAgent = form.AuthorizedAgent
                    }
                }
            };

            if (form.AuthorizedAgent && form.Agents != null)
            {
                dto.Agents = new ConsumerAgentDto
                {
                    FirstName = form.Agents!.FirstName,
                    LastName = form.Agents!.LastName,
                    Email = form.Agents!.Email,
                    BusinessName = form.Agents!.BusinessName,
                    IsActive = true
                };
            }

            // Add new items that need to be saved to child tables
            var newItems = GetNewItemsOnly(form);
            if (newItems != null && (newItems.Names.Any() || newItems.EmailAddresses.Any() ||
                                   newItems.PhoneNumbers.Any() || newItems.ZipCodes.Any() || newItems.MAIDs.Any() ||
                                   newItems.TVIDs.Any() || newItems.VINs.Any() ||
                                   newItems.DeviceIdentifiers.Any()))
            {
                dto.NewItems = newItems;
            }

            return dto;
        }
        private ConsumerIdentityFormDto? GetNewItemsOnly(ConsumerIdentityFormDto form)
        {
            var newItems = new ConsumerIdentityFormDto
            {
                ConsumerGuid = form.ConsumerGuid,
                DateOfBirth = form.DateOfBirth,
                AuthorizedAgent = form.AuthorizedAgent,
                Names = form.Names.Where(n => n.DbId == null && n.TempId.HasValue).ToList(),
                EmailAddresses = form.EmailAddresses.Where(e => e.DbId == null && e.TempId.HasValue).ToList(),
                PhoneNumbers = form.PhoneNumbers.Where(p => p.DbId == null && p.TempId.HasValue).ToList(),
                ZipCodes = form.ZipCodes.Where(z => z.DbId == null && z.TempId.HasValue).ToList(),
                DeviceIdentifiers = form.DeviceIdentifiers.Where(d => d.DbId == null && d.TempId.HasValue).ToList(),
                MAIDs = form.MAIDs.Where(m => m.DbId == null && m.TempId.HasValue).ToList(),
                TVIDs = form.TVIDs.Where(t => t.DbId == null && t.TempId.HasValue).ToList(),
                VINs = form.VINs.Where(v => v.DbId == null && v.TempId.HasValue).ToList(),
                Agents = form.Agents
            };

            // Return null if no new items
            if (!newItems.Names.Any() && !newItems.EmailAddresses.Any() &&
                !newItems.PhoneNumbers.Any() && !newItems.ZipCodes.Any() && !newItems.MAIDs.Any() &&
                !newItems.TVIDs.Any() && !newItems.VINs.Any() &&
                !newItems.DeviceIdentifiers.Any())
            {
                return null;
            }

            return newItems;
        }

        public virtual async Task SendConfirmationEmailAsync(string userId, string email, string message)
        {
            var requestBody = new ConfirmationEmailRequest { UserId = userId, Email = email, Message = message };
            //var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}email-verification/send-confirmation", requestBody);
            var response = await SendRequestAsync(HttpMethod.Post, $"email-verification/send-confirmation", requestBody);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = GenerateErrorMessage(response);
                _logger.LogError(errorMessage);

                throw new ArgumentException(errorMessage);
            }
        }
        public async Task<Guid?> CreateConsumerActivityLogAsync(ConsumerActivityLogDto activityLogDto)
        {
            try
            {
                var response = await SendRequestAsync(HttpMethod.Post, "Consumer/CreateConsumerActivityLog", activityLogDto);

                if (response.IsSuccessStatusCode)
                {
                    var resultContent = await response.Content.ReadAsStringAsync();
                    if (string.IsNullOrWhiteSpace(resultContent))
                    {
                        return null;
                    }

                    try
                    {
                        var jsonResponse = JObject.Parse(resultContent);
                        if (jsonResponse["Id"] != null)
                        {
                            return jsonResponse["Id"].ToObject<Guid>();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error parsing consumer activity log response: {ex.Message}");
                    }
                    return null;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorResult = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"Consumer activity log creation failed: {errorResult}");
                }

                throw new HttpRequestException($"Error creating consumer activity log: {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error creating consumer activity log: {ex.Message}");
            }
        }
        public async Task LogConsumerActivityAsync(string activityType, string activityLog, Guid? consumerGuid = null, Guid? dropRequestId = null)
        {
            try
            {
                var activityLogDto = new ConsumerActivityLogDto
                {
                    ConsumerGuid = consumerGuid,
                    DropRequestId = dropRequestId,
                    ActivityType = activityType,
                    ActivityLog = activityLog,
                    ActivityBy = "Consumer",
                    CreatedAt = DateTime.UtcNow
                };

                await CreateConsumerActivityLogAsync(activityLogDto);
            }
            catch (Exception ex)
            {
                // Log error but don't throw - activity logging shouldn't break the flow
                Console.WriteLine($"Error logging consumer activity: {ex.Message}");
            }
        }
    }
}