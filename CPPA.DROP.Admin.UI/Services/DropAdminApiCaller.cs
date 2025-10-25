using CPPA.DROP.Admin.UI.Services.Databroker.Models;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.CppaUsers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.DTOs.Zendesk;
using CPPA.SharedKernel.Results;
using Microsoft.AspNetCore.Components;
using Microsoft.Identity.Abstractions;
using Newtonsoft.Json;
using System.Net.Http;

namespace CPPA.DROP.Admin.UI.Services
{
    public class DropAdminApiCaller : BaseApiCaller
    {
        private readonly NavigationManager _navigation;

        public DropAdminApiCaller(
            IHttpClientFactory httpClientFactory,
            IDownstreamApi downstreamApi,
            IConfiguration configuration,
            NavigationManager navigation
        ) : base(httpClientFactory,downstreamApi, configuration)
        {
            _navigation = navigation;
        }

        public async Task<DataBrokerListResponseDto?> GetDataBrokersAsync(int pageNumber = 1, int pageSize = int.MaxValue)
        {
            var url = $"api/Databroker/getlist?PageNumber={pageNumber}&PageSize={pageSize}";
          
            return await sendRequestAsync<DataBrokerListRequestDto, DataBrokerListResponseDto>(HttpMethod.Get, url, null);
        }

        public async Task<DataBrokerSnapshotDto?> GetDataBrokerSnapshotAsync(Guid dataBrokerId)
        {
            var url = $"api/Databroker/snapshot/{dataBrokerId}";
            return await sendRequestAsync<object, DataBrokerSnapshotDto>(HttpMethod.Get, url, null);
        }
        public async Task<DataBrokerReadDto?> GetDataBrokerById(Guid dataBrokerId)
        {
            var url = $"api/Databroker/{dataBrokerId}";
            return await sendRequestAsync<object, DataBrokerReadDto>(HttpMethod.Get, url, null);
        }

        public async Task<bool> UpdateDataBrokerProfileAsync(DataBrokerProfileUpdateDto profileDto)
        {
            var url = "api/DataBroker/Profile";
            await sendRequestAsync<DataBrokerProfileUpdateDto, object>(HttpMethod.Put, url, profileDto);
            return true;
        }
        public async Task<bool> UpdateDataBrokerStatusAsync(DataBrokerStatusUpdateDto statusDto)
        {
            var url = "api/DataBroker/status";
            await sendRequestAsync<DataBrokerStatusUpdateDto, object>(HttpMethod.Put, url, statusDto);
            return true;
        }

        public async Task<CommunicationTemplateListResponseDto?> GetCommunicationTemplatesAsync(int pageNumber = 1, int pageSize = 10)
        {
            var url = "api/CommunicationTemplate/getlist";
            var requestDto = new CommunicationTemplateListRequestDto
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return await sendRequestAsync<CommunicationTemplateListRequestDto, CommunicationTemplateListResponseDto>(HttpMethod.Get, url, requestDto);
        }

        public async Task<CommunicationTemplateReadDto?> GetCommunicationTemplateAsync(Guid id)
        {
            var url = $"api/CommunicationTemplate/{id}";
            return await sendRequestAsync<object, CommunicationTemplateReadDto>(HttpMethod.Get, url, null);
        }

        public async Task<bool> UpdateCommunicationTemplateAsync(Guid id, CommunicationTemplateUpdateDto dto)
        {
            var url = "api/CommunicationTemplate/update";
            var req = await sendRequestAsync<CommunicationTemplateUpdateDto, object>(HttpMethod.Put, url, dto);
            return true;
        }

        public async Task<DataBrokerUserDto?> CreateDataBrokerAsync(DataBrokerUserCreateDto dto)
        {
            var url = "api/Databroker/create";
            return await sendRequestAsync<DataBrokerUserCreateDto, DataBrokerUserDto>(HttpMethod.Post, url, dto);
        }


        //public async Task<DataBrokerDto?> CreateDataBrokerAsync(DataBrokerCreateDto dto)
        //{
        //    var url = "api/Databroker/create-databroker";
        //    return await sendRequestAsync<DataBrokerCreateDto, DataBrokerDto>(HttpMethod.Post, url, dto);
        //}
        public async Task<bool> CreateDataBrokerAsync(DataBrokerCreateDto dto)
        {
            var url = "api/DataBroker/create-databroker";
            await sendRequestAsync<DataBrokerCreateDto, object>(HttpMethod.Post, url, dto);
            return true;
        }

        public async Task<bool> CreateCpaaUsersync(CppaUserCreateDto dto)
        {
            var url = "api/Accounts/create";
            var req = await sendRequestAsync<CppaUserCreateDto, object>(HttpMethod.Post, url, dto);
            return true;
        }

        public async Task<CppaUserListResponseDto> GetCpaaUsersAsync(int pageNumber = 1, int pageSize = 100)
        {
            var url = "api/Accounts/getlist";
            var requestDto = new CppaUserListRequestDto
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return await sendRequestAsync<CppaUserListRequestDto, CppaUserListResponseDto>(HttpMethod.Get, url, requestDto);
        }

        public async Task<List<LookUpCodeDto>> GetDropdownDataAsync(string name)
        {

            var url = $"api/dropdown/{name}";
            return await sendRequestAsync<object, List<LookUpCodeDto>>(HttpMethod.Get, url, null);
        }

        public async Task<List<DatabrokerPaymentDto>> GetDatabrokerPaymentsAsync(string id)
        {

            var url = $"api/databroker/payments/{id}";

            return await sendRequestAsync<object, List<DatabrokerPaymentDto>>(HttpMethod.Get, url, null);
        }

        public async Task<byte[]> GetDatabrokerPaymentInvoiceAsync(string id)
        {
            return await sendDownloadRequestAsync(HttpMethod.Get, $"api/invoice/receipt/{id}");
        }
        public async Task<TicketStatisticsDto?> GetTicketStatisticsAsync()
        {
            var url = "api/AdminHome/statistics";
            return await sendRequestAsync<object, TicketStatisticsDto>(HttpMethod.Get, url, null);
        }
        public async Task<int> GetUnassignedTicketsCountAsync()
        {
            var url = "api/AdminHome/unassigned/count";
            return await sendRequestAsync<object, int>(HttpMethod.Get, url, null);
        }
        public async Task<List<ZendeskTicketDto>> GetUnassignedTicketsAsync()
        {
            var url = "api/AdminHome/unassigned";
            return await sendRequestAsync<object, List<ZendeskTicketDto>>(HttpMethod.Get, url, null);
        }
        public async Task<ConsumerListResponseDto?> GetConsumerStatisticsAsync()
        {
            var url = "api/AdminHome/consumers/statistics";
            return await sendRequestAsync<object, ConsumerListResponseDto>(HttpMethod.Get, url, null);
        }
        public async Task<DropRequestRatingsDto?> GetDropRequestRatingsAsync()
        {
            var url = "api/AdminHome/droprequests/ratings";
            return await sendRequestAsync<object, DropRequestRatingsDto>(HttpMethod.Get, url, null);
        }
        public async Task<List<CountryListDto>> GetCountryListAsync()
        {
            var url = "api/country/list";
            return await sendRequestAsync<object, List<CountryListDto>>(HttpMethod.Get, url, null);
        }
       
        public async Task<ConsumerIdentityFormDto?> PostConsumerProfileAsync(ConsumerIdentityFormDto request)
        {
            var url = "api/Consumer/PostConsumerProfile";
            return await sendRequestAsync<ConsumerIdentityFormDto, ConsumerIdentityFormDto>(HttpMethod.Post, url, request);
        }

        public async Task<bool> UpdateDeletionStatusAsync(UpdateDeletionStatusRequest request)
        {
            var url = "api/Consumer/UpdateDeletionStatus";
            await sendRequestAsync<UpdateDeletionStatusRequest, object>(HttpMethod.Put, url, request);
            return true;
        }
        public async Task<object?> GetDropRequestByConsumerGuidAsync(Guid consumerGuid)
        {
            var url = $"api/Consumer/GetDropRequestByConsumerGuid?consumerGuid={consumerGuid}";
            return await sendRequestAsync<object, object>(HttpMethod.Get, url, null);
        }
        public async Task<object?> GetDataBrokerDeletionStatuses(Guid requestId)
        {
            var url = $"api/Consumer/GetDataBrokerDeletionStatuses/?requestId={requestId}";
            return await sendRequestAsync<object, object>(HttpMethod.Get, url, null);
        }
        public async Task<ConsumerReadDto?> GetConsumerByDropRequestIdAsync(Guid dropRequestId)
        {
            var url = $"api/Consumer/GetConsumerByDropRequestId/{dropRequestId}";
            return await sendRequestAsync<object, ConsumerReadDto>(HttpMethod.Get, url, null);
        }
        public async Task<DataBrokerDeletionStatusCountDto?> GetDataBrokerDeletionStatusesAsync(Guid requestId)
        {
            var url = $"api/Consumer/GetDataBrokerDeletionStatuses?requestId={requestId}";
            return await sendRequestAsync<object, DataBrokerDeletionStatusCountDto>(HttpMethod.Get, url, null);
        }
        public async Task<DropRequestReadDto?> GetDropRequestByIdAsync(Guid dropRequestId)
        {
            var url = $"api/Consumer/GetDropRequestInfo/{dropRequestId}";
            return await sendRequestAsync<object, DropRequestReadDto>(HttpMethod.Get, url, null);
        }
        public async Task<List<GetAllDataBrokersDto>> GetAllDataBrokersAsync(Guid requestId)
        {
            var url = $"api/Databroker/GetAllDataBrokers?requestId={requestId}";
            return await sendRequestAsync<object, List<GetAllDataBrokersDto>>(HttpMethod.Get, url, null) ?? new List<GetAllDataBrokersDto>();
        }

        public async Task<string> UpdateExcludedBrokersAsync(UpdateExcludedBrokersRequestDto updateData)
        {
            var url = "api/Consumer/UpdateExcludedBrokers";
            var response = await sendRequestAsync<UpdateExcludedBrokersRequestDto, string>(HttpMethod.Post, url, updateData);
            return response ?? "Update completed successfully";
        }
        public async Task<List<ConsumerActivityLogDto>> GetConsumerActivityLogsAsync(Guid consumerGuid)
        {
            var url = $"api/Consumer/GetConsumerActivityLogs/{consumerGuid}";
            // Use dynamic to avoid deserialization issues with PaginatedResult's parameterized constructor
            var result = await sendRequestAsync<object, ActivityLogResponseWrapper>(HttpMethod.Get, url, null);
            return result?.Items ?? new List<ConsumerActivityLogDto>();
        }

        public async Task<List<ConsumerNotesDto>> GetConsumerNotesByDropRequestAsync(Guid dropRequestId)
        {
            var url = $"api/Consumer/GetConsumerNotesByDropRequest/{dropRequestId}";
            var result = await sendRequestAsync<object, ActivityNotesResponseWrapper>(HttpMethod.Get, url, null);
            return result?.Items ?? new List<ConsumerNotesDto>();
        }

        public async Task<Guid> CreateConsumerNoteAsync(ConsumerNotesDto noteDto)
        {
            var url = "api/Consumer/CreateConsumerNote";
            var response = await sendRequestAsync<ConsumerNotesDto, object>(HttpMethod.Post, url, noteDto);
            // Extract the noteId from the response
            if (response is System.Text.Json.JsonElement jsonElement && jsonElement.TryGetProperty("noteId", out var noteIdElement))
            {
                return noteIdElement.GetGuid();
            }
            return Guid.Empty;
        }
        public async Task<Guid?> CreateConsumerActivityLogAsync(ConsumerActivityLogDto activityLogDto)
        {
            try
            {
                var url = "api/Consumer/CreateConsumerActivityLog";
                var response = await sendRequestAsync<ConsumerActivityLogDto, object>(HttpMethod.Post, url, activityLogDto);

                if (response is System.Text.Json.JsonElement jsonElement && jsonElement.TryGetProperty("Id", out var idElement))
                {
                    return idElement.GetGuid();
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating consumer activity log: {ex.Message}");
                return null;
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
                    ActivityBy = "Admin",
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
        public async Task<bool> UpdateDropRequestFeedbackAsync(DropRequestFeedbackUpdateDto feedbackUpdate)
        {
            try
            {
                var url = "api/Consumer/UpdateDropRequestFeedback";
                await sendRequestAsync<DropRequestFeedbackUpdateDto, object>(HttpMethod.Put, url, feedbackUpdate);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating drop request feedback: {ex.Message}");
                return false;
            }
        }
        //public async Task<Databroker.Models.FinancialYearDto> GetDueAmountAsync()
        //{
        //    //var client = _httpClientFactory.CreateClient("DataBrokerApi");
        //    //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
        //    //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        //    //var scopes = _configuration["Api:Scopes"]?.Split(" ");
        //    //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
        //    //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        //    //var response = await client.GetAsync($"api/payment/dueAmount");

        //    var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options => options.RelativePath = $"api/payment/dueAmount");


        //    if (response.IsSuccessStatusCode)
        //    {
        //        var result = await response.Content.ReadAsStringAsync();

        //        if (string.IsNullOrEmpty(result))
        //        {
        //            return null;
        //        }
        //        else
        //        {
        //            return await response?.Content?.ReadFromJsonAsync<FinancialYearDto>();
        //        }
        //    }
        //    throw new HttpRequestException($"Error fetching due amount");
        //}
    }
}
