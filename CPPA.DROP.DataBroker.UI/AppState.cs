using System.Net.NetworkInformation;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.DROP.DataBroker.UI.Services;
using CPPA.SharedKernel.DTOs.DataBrokers;
using Microsoft.AspNetCore.Components.Authorization;
using Newtonsoft.Json;

namespace CPPA.DROP.DataBroker.UI
{
    public class AppState
    {
        private readonly AuthenticationStateProvider _authStateProvider;

        public AppState(AuthenticationStateProvider authStateProvider)
        {
            _authStateProvider = authStateProvider;
        }

        public DataBrokerUserDto? DataBrokerUser { get; set; }
        public DataBrokerSnapshotDto? DataBrokerSnapshot { get; set; }
        public List<DataBrokerQuestionDto> DatabrokerQuestions { get; set; } = new();
        public List<DataBrokerQuestionAnswerDto> DatabrokerQuestionAnswers { get; set; } = new();
        public string Status { get; set; } = "Draft";
        public bool LoadedSavedAnswers = false;
        public int QuestionsYear = DateTime.Now.Year;
        public int CurrentStep = 1;

        public event Action? OnChange;

        private async Task<bool> IsUserAuthenticatedAsync()
        {
            var authState = await _authStateProvider.GetAuthenticationStateAsync();
            return authState.User.Identity?.IsAuthenticated == true;
        }

        public async Task LoadDatabroker(DataBrokerApiClient dataBorkerApiClient)
        {
            if (!await IsUserAuthenticatedAsync())
                throw new InvalidOperationException("User is not authenticated.");

            DataBrokerUser = await dataBorkerApiClient.GetDataBrokerUserAsync();

            if (DataBrokerUser?.Databroker?.Address != null)
                DataBrokerUser.Databroker.AddressFields = JsonConvert.DeserializeObject<DataBrokerAddressDto>(DataBrokerUser.Databroker.Address);

            OnChange?.Invoke();
        }

        public async Task LoadDataBrokerSnapshot(DataBrokerApiClient dataBorkerApiClient)
        {
            if (!await IsUserAuthenticatedAsync())
                throw new InvalidOperationException("User is not authenticated.");

            if (DataBrokerUser == null)
            {
                await LoadDatabroker(dataBorkerApiClient);
            }

            if (DataBrokerUser != null)
                DataBrokerSnapshot = await dataBorkerApiClient.GetDataBrokerSnapshotAsync(DataBrokerUser.DatabrokerId);
        }

        public async Task LoadAnnualRegistrationQuestions(DataBrokerApiClient dataBorkerApiClient)
        {
            if (!await IsUserAuthenticatedAsync())
                throw new InvalidOperationException("User is not authenticated.");

            DatabrokerQuestions = await dataBorkerApiClient.GetAnnualRegistrationQuestionsAsync();
        }

        public async Task LoadAnnualRegistrationAnswers(DataBrokerApiClient dataBorkerApiClient)
        {
            if (!await IsUserAuthenticatedAsync())
                throw new InvalidOperationException("User is not authenticated.");

            if (DataBrokerUser == null)
            {
                await LoadDatabroker(dataBorkerApiClient);
            }

            if (DataBrokerUser != null)
                DatabrokerQuestionAnswers = await dataBorkerApiClient.GetAnnualRegistrationAnswersAsync(DataBrokerUser.DatabrokerId);
        }

        public bool CanUseAnnualRegistrationForm()
        {
            if (DataBrokerUser != null)
            {
                var BrokerStatusCodeId = DataBrokerUser.Databroker.StatusCodeId;
                if (BrokerStatusCodeId != DataBrokerStatusIds.Inactive
                        && BrokerStatusCodeId != DataBrokerStatusIds.Suspended
                        && BrokerStatusCodeId != DataBrokerStatusIds.PendingApproval)
                {
                    return true;
                }
            }
            return false;
        }
    }
}

//using System.Net.NetworkInformation;
//using CPPA.Domain.Entities.CpaaAdmin;
//using CPPA.DROP.DataBroker.UI.Services;
//using CPPA.SharedKernel.DTOs.DataBrokers;
//using Microsoft.AspNetCore.Components.Routing;
//using Newtonsoft.Json;

//namespace CPPA.DROP.DataBroker.UI
//{
//    public class AppState
//    {
//        public DataBrokerUserDto? DataBrokerUser { get; set; }

//        public DataBrokerSnapshotDto? DataBrokerSnapshot { get; set; }

//        public List<DataBrokerQuestionDto> DatabrokerQuestions { get; set; } = new();

//        public List<DataBrokerQuestionAnswerDto> DatabrokerQuestionAnswers { get; set; } = new();

//        public string Status { get; set; } = "Draft";

//        public bool LoadedSavedAnswers = false;

//        public int QuestionsYear = DateTime.Now.Year;

//        public int CurrentStep = 1;

//        // You can raise events if you want to notify UI on change
//        public event Action? OnChange;

//        public async Task LoadDatabroker(DataBrokerApiClient dataBorkerApiClient)
//        {
//            DataBrokerUser = await dataBorkerApiClient.GetDataBrokerUserAsync();

//            if (DataBrokerUser?.Databroker?.Address != null)
//                DataBrokerUser.Databroker.AddressFields = JsonConvert.DeserializeObject<DataBrokerAddressDto>(DataBrokerUser.Databroker.Address);

//            OnChange?.Invoke();
//        }

//        public async Task LoadDataBrokerSnapshot(DataBrokerApiClient dataBorkerApiClient)
//        {
//            if (DataBrokerUser == null)
//            {
//                await LoadDatabroker(dataBorkerApiClient);
//            }

//            if (DataBrokerUser != null)
//                DataBrokerSnapshot = await dataBorkerApiClient.GetDataBrokerSnapshotAsync(DataBrokerUser.DatabrokerId);
//        }

//        public async Task LoadAnnualRegistrationQuestions(DataBrokerApiClient dataBorkerApiClient)
//        {
//            DatabrokerQuestions = await dataBorkerApiClient.GetAnnualRegistrationQuestionsAsync();
//        }

//        public async Task LoadAnnualRegistrationAnswers(DataBrokerApiClient dataBorkerApiClient)
//        {
//            if (DataBrokerUser == null)
//            {
//                await LoadDatabroker(dataBorkerApiClient);
//            }

//            if (DataBrokerUser != null)
//                DatabrokerQuestionAnswers = await dataBorkerApiClient.GetAnnualRegistrationAnswersAsync(DataBrokerUser.DatabrokerId);
//        }



//        // Adding some conditionals that's common in different parts of the app (mainly in various components and the Nav menu).
//        // Please let me know if you'd like it somewhere else or done in another way. - Arjun


//        /// <summary>
//        /// Determines whether the annual registration form can be used by the current data broker user.
//        /// The form should only be available only if the user's data broker status is not Inactive, Suspended, or PendingApproval.
//        /// </summary>
//        /// <returns>
//        /// True if the annual registration form can be used; otherwise, false.
//        /// </returns>
//        public bool CanUseAnnualRegistrationForm()
//        {
//            if (DataBrokerUser != null)
//            {
//                var BrokerStatusCodeId = DataBrokerUser.Databroker.StatusCodeId;

//                // Can't be any of these statuses to show the annual registration form 
//                if (BrokerStatusCodeId != DataBrokerStatusIds.Inactive
//                        && BrokerStatusCodeId != DataBrokerStatusIds.Suspended
//                        && BrokerStatusCodeId != DataBrokerStatusIds.PendingApproval)
//                {
//                    return true;
//                }
//            }

//            return false;
//        }


//    }
//}
