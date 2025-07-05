using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Consumer;
using CPPA.SharedKernel.DTOs.Consumers;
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
            consumerDto.ConsumerStatusId = ConsumerStatusIds.Active;
            foreach (var name in consumerDto.Names)
                name.DeletionStatusId = DeletionStatusIds.ReadyForDeletion;

            foreach (var email in consumerDto.Emails)
                email.DeletionStatusId = DeletionStatusIds.ReadyForDeletion;

            foreach (var device in consumerDto.Devices)
                device.DeletionStatusId = DeletionStatusIds.ReadyForDeletion;

            foreach (var zip in consumerDto.ZipCodes)
                zip.DeletionStatusId = DeletionStatusIds.ReadyForDeletion;

            foreach (var phone in consumerDto.Phones)
                phone.DeletionStatusId = DeletionStatusIds.ReadyForDeletion;

            var response = await client.PostAsJsonAsync("api/Consumer/CreateConsumer", consumerDto);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Guid>();
            }

            throw new HttpRequestException($"Error creating consumer: {response.ReasonPhrase}");
        }
    }
}
