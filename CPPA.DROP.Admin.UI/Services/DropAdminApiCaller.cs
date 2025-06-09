using CPPA.DROP.Admin.UI.Services.Databroker.Models;
using CPPA.SharedKernel.DTOs.DataBrokers;
using Microsoft.AspNetCore.Components;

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

        public async Task<DataBrokerListResponseDto?> GetDataBrokersAsync(int pageNumber = 1, int pageSize = 10)
        {
            var url = "api/Databroker/getlist";
            var requestDto = new DataBrokerListRequestDto
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return await sendRequestAsync<DataBrokerListRequestDto, DataBrokerListResponseDto>(HttpMethod.Post, url, requestDto);
        }

        public async Task<DataBrokerSnapshotDto?> GetDataBrokerSnapshotAsync(Guid dataBrokerId)
        {
            var url = $"api/Databroker/snapshot/{dataBrokerId}";
            return await sendRequestAsync<object, DataBrokerSnapshotDto>(HttpMethod.Get, url, null);
        }

    }
}
