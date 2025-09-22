using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Text.Json;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace CPPA.DROP.Consumer.UI.Services
{
    public class SharedRequestService
    {
        // To store the current RequestID
        public Guid CurrentRequestId { get; private set; }
        public Guid CurrentConsumerGuidId { get; private set; }

        // To store pending databroker selections before form submission
        public List<GetAllDataBrokersDto> PendingSelections { get; private set; } = new List<GetAllDataBrokersDto>();

        // To store pending IncludeFutureDB setting before form submission
        public bool? PendingIncludeFutureDB { get; private set; }

        // To store form data during navigation
        public ConsumerIdentityFormDto? StoredFormData { get; private set; }
        public bool HasStoredFormData => StoredFormData != null;

        // To manage authentication reset state
        public bool ShouldResetAuthentication { get; private set; } = false;

        // To store processing date for success page
        public string ProcessingDate { get; private set; } = string.Empty;

        private readonly AuthenticationStateProvider _authStateProvider;
        private readonly ConsumerApiClient _consumerApiClient;
        private readonly IJSRuntime _jsRuntime;

        public SharedRequestService(AuthenticationStateProvider authStateProvider, ConsumerApiClient consumerApiClient, IJSRuntime jsRuntime)
        {
            _authStateProvider = authStateProvider;
            _consumerApiClient = consumerApiClient;
            _jsRuntime = jsRuntime;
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

        // Save pending IncludeFutureDB setting
        public void SavePendingIncludeFutureDB(bool includeFutureDB)
        {
            PendingIncludeFutureDB = includeFutureDB;
        }

        // Clear pending IncludeFutureDB setting
        public void ClearPendingIncludeFutureDB()
        {
            PendingIncludeFutureDB = null;
        }

        // Save form data for navigation
        public async Task SaveFormDataAsync(ConsumerIdentityFormDto formData)
        {
            StoredFormData = formData;
            try
            {
                var jsonData = JsonSerializer.Serialize(formData, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true
                });
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "storedFormData", jsonData);
            }
            catch (Exception)
            {
                // Fallback to in-memory storage if localStorage fails
            }
        }

        // Retrieve and clear stored form data
        public async Task<ConsumerIdentityFormDto?> GetAndClearStoredFormDataAsync()
        {
            // First try to get from localStorage
            try
            {
                var jsonData = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "storedFormData");
                if (!string.IsNullOrEmpty(jsonData))
                {
                    var formData = JsonSerializer.Deserialize<ConsumerIdentityFormDto>(jsonData, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });

                    // Clear from localStorage
                    await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "storedFormData");

                    // Also clear from memory
                    StoredFormData = null;

                    return formData;
                }
            }
            catch (Exception)
            {
                // Fallback to in-memory storage
            }

            // Fallback to in-memory storage
            var data = StoredFormData;
            StoredFormData = null;
            return data;
        }

        // Clear stored form data
        public async Task ClearStoredFormDataAsync()
        {
            StoredFormData = null;
            try
            {
                await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "storedFormData");
            }
            catch (Exception)
            {
                // Ignore errors when clearing
            }
        }

        // Synchronous versions for backward compatibility
        public void SaveFormData(ConsumerIdentityFormDto formData)
        {
            StoredFormData = formData;
            // Fire and forget async call
            _ = SaveFormDataAsync(formData);
        }

        public ConsumerIdentityFormDto? GetAndClearStoredFormData()
        {
            // Return from memory immediately, async call will handle localStorage
            var data = StoredFormData;
            StoredFormData = null;
            return data;
        }

        public void ClearStoredFormData()
        {
            StoredFormData = null;
            // Fire and forget async call
            _ = ClearStoredFormDataAsync();
        }

        // Set authentication reset flag
        public void SetAuthenticationReset()
        {
            ShouldResetAuthentication = true;
        }

        // Clear authentication reset flag
        public void ClearAuthenticationReset()
        {
            ShouldResetAuthentication = false;
        }

        // Set processing date for success page
        public void SetProcessingDate(string processingDate)
        {
            ProcessingDate = processingDate;
        }

        // Get and clear processing date
        public string GetAndClearProcessingDate()
        {
            var date = ProcessingDate;
            ProcessingDate = string.Empty;
            return date;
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
                var (dropRequest, _) = await _consumerApiClient.GetDropRequestByConsumerGuidAsync(consumerGuid);
                return dropRequest?.Id;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}