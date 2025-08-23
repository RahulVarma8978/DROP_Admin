using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;

namespace CPPA.DROP.Consumer.UI.Services
{
    public class NavigationStateService
    {
        public event Action? OnRequestIdChanged;
        private bool _hasRequestId = false;
        private bool _cameFromSuccessPage = false;
        private string _dropRequestProcessDate = string.Empty;

        public bool HasRequestId => _hasRequestId;
        public bool CameFromSuccessPage => _cameFromSuccessPage;
        public string DropRequestProcessDate => _dropRequestProcessDate;

        public void SetRequestIdStatus(bool hasRequestId)
        {
            if (_hasRequestId != hasRequestId)
            {
                _hasRequestId = hasRequestId;
                try
                {
                    OnRequestIdChanged?.Invoke();
                }
                catch (InvalidOperationException)
                {

                    Console.WriteLine("Warning: SetRequestIdStatus called from background thread. Use SetRequestIdStatusAsync instead.");
                }
            }
        }


        public async Task CheckAndUpdateRequestIdStatus(string userId)
        {
            try
            {

                var hasRequest = !string.IsNullOrEmpty(userId);
                SetRequestIdStatus(hasRequest);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking requestId status: {ex.Message}");
                SetRequestIdStatus(false);
            }
        }

        public void SetCameFromSuccessPage(bool cameFromSuccess, string processDate = "")
        {
            _cameFromSuccessPage = cameFromSuccess;
            _dropRequestProcessDate = processDate;
        }

        public void ClearSuccessPageNavigation()
        {
            _cameFromSuccessPage = false;
            _dropRequestProcessDate = string.Empty;
        }
    }
}