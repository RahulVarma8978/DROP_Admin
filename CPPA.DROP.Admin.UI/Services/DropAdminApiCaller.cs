using CPPA.DROP.Admin.UI.Services.Databroker.Models;
using CPPA.SharedKernel.DTOs.CppaUsers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;
using System.Net.Http;

namespace CPPA.DROP.Admin.UI.Services
{
    public class DropAdminApiCaller : BaseApiCaller
    {
        private readonly NavigationManager _navigation;

        public DropAdminApiCaller(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            NavigationManager navigation
        ) : base(httpClientFactory, configuration)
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
    }
}
