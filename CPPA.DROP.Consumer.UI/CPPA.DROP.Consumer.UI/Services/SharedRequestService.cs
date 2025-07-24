using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using Microsoft.AspNetCore.Components.Authorization;

namespace CPPA.DROP.Consumer.UI.Services
{
    public class SharedRequestService
    {
        // To store the current RequestID
        public Guid CurrentRequestId { get; private set; }
        public Guid CurrentConsumerGuidId { get; private set; }


        // To store pending databroker selections before form submission
        public List<GetAllDataBrokersDto> PendingSelections { get; private set; } = new List<GetAllDataBrokersDto>();
        private readonly AuthenticationStateProvider _authStateProvider;
        private readonly ConsumerApiClient _consumerApiClient;

        public SharedRequestService(AuthenticationStateProvider authStateProvider, ConsumerApiClient consumerApiClient)
        {
            _authStateProvider = authStateProvider;
            _consumerApiClient = consumerApiClient; 
        }

        // Method to update the RequestID
        public void SetRequestId(Guid requestId)
        {
            CurrentRequestId = requestId;
        }

        public void SetConsumerGuidId(Guid consumerGuidId)
        {
            CurrentConsumerGuidId = consumerGuidId;
        }

        // Save pending selections from DataBrokerList
        public void SavePendingSelections(List<GetAllDataBrokersDto> selections)
        {
            PendingSelections = selections;
        }

        // Clear pending selections
        public void ClearPendingSelections()
        {
            PendingSelections.Clear();
        }

        // Event to notify subscribers when RequestID changes
        public event Action<Guid> OnRequestIdChanged;

        // Method to notify subscribers
        public void NotifyRequestIdChanged()
        {
            OnRequestIdChanged?.Invoke(CurrentRequestId);
        }

        public async Task<Guid?> GetAuthenticatedConsumerGuidAsync()
        {
            var authState = await _authStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            if (!user.Identity?.IsAuthenticated ?? true)
                return null;

            var subClaim = user.FindFirst(ClaimTypes.NameIdentifier) ?? user.FindFirst("sub");

            return Guid.TryParse(subClaim?.Value, out Guid guid) ? guid : null;
        }
        public async Task<Guid?> GetMostRecentDropRequestIdAsync(Guid consumerGuid)
        {
            try
            {
                // Get the most recent drop request for the consumer
                var dropRequest = await _consumerApiClient.GetDropRequestByConsumerGuidAsync(consumerGuid);
                return dropRequest?.Id;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}