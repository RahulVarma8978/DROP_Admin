using System.Net.NetworkInformation;
using Blazorise.Extensions;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.DROP.DataBroker.UI.Services;
using CPPA.SharedKernel.DTOs.DataBrokers;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.Graph.Drives.Item.Items.Item.Workbook.Functions.True;
using Microsoft.Extensions.Azure;
using Newtonsoft.Json;

namespace CPPA.DROP.DataBroker.UI
{
    public class AppState
    {
        public DataBrokerUserDto? DataBrokerUser { get; set; }
        public DataBrokerSnapshotDto? DataBrokerSnapshot { get; set; }
        public List<DataBrokerQuestionDto> DatabrokerQuestions { get; set; } = new();
        public List<DataBrokerQuestionAnswerDto> DatabrokerQuestionAnswers { get; set; } = new();

        public DatabrokerAdditionalInformationDto DatabrokerAdditionalInformation { get; set; }

        public string Status { get; set; } = "Draft";
        public bool LoadedSavedAnswers = false;
        public int QuestionsYear = DateTime.Now.Year;
        public int CurrentStep = 1;

        public event Action? OnChange;

        private ProtectedSessionStorage _sessionStorage;

        public AppState(ProtectedSessionStorage storage)
        {
            _sessionStorage = storage;
        }

        public async Task LoadDatabroker(DataBrokerApiClient dataBorkerApiClient)
        {
            DataBrokerUser = await dataBorkerApiClient.GetDataBrokerUserAsync();

            if (DataBrokerUser?.Databroker?.Address != null)
                DataBrokerUser.Databroker.AddressFields = JsonConvert.DeserializeObject<DataBrokerAddressDto>(DataBrokerUser.Databroker.Address);

            if (DataBrokerUser != null && DataBrokerUser.Databroker?.StatusCodeId != null)
                // store status id for sidebar navlink visibility
                await _sessionStorage.SetAsync("DataBroker", DataBrokerUser!.Databroker.StatusCodeId);

            DatabrokerAdditionalInformation = await dataBorkerApiClient.GetDatabrokerAdditionalInformationByDatabrokerId(DataBrokerUser.DatabrokerId);
            if (DatabrokerAdditionalInformation is null) 
                DatabrokerAdditionalInformation = new DatabrokerAdditionalInformationDto { 
                    Id = Guid.NewGuid(),
                    DatabrokerId = DataBrokerUser.DatabrokerId
                };

            OnChange?.Invoke();
        }


        // Session storage related gets and deletes for the statusCodeId

        public async Task<Guid?> GetDatabrokerStatusCodeId()
        {

            // Try getting it from session storage
            var broker = await _sessionStorage.GetAsync<Guid>("DataBroker");

            if (broker.Success)
            {
                return broker.Value;
            }

            return null;
        }

        public async Task DeleteDatabrokerStatusCodeId()
        {
            await _sessionStorage.DeleteAsync("DataBroker");
        }


        public async Task LoadDataBrokerSnapshot(DataBrokerApiClient dataBorkerApiClient)
        {

            if (DataBrokerUser == null)
            {
                await LoadDatabroker(dataBorkerApiClient);
            }

            if (DataBrokerUser != null)
                DataBrokerSnapshot = await dataBorkerApiClient.GetDataBrokerSnapshotAsync(DataBrokerUser.DatabrokerId);
        }

        public async Task LoadAnnualRegistrationQuestions(DataBrokerApiClient dataBorkerApiClient)
        {
            DatabrokerQuestions = await dataBorkerApiClient.GetAnnualRegistrationQuestionsAsync();
            DatabrokerQuestions = DatabrokerQuestions.OrderBy(x => x.Orderby).ToList();
        }

        public async Task LoadAnnualRegistrationAnswers(DataBrokerApiClient dataBorkerApiClient)
        {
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
        
        public bool CanUseDeletionRequests()
        {
            if (DataBrokerUser?.Databroker == null || DataBrokerUser?.Databroker.DatabrokerPayments.Count == 0) return false;

            var dataBrokerPayment = DataBrokerUser?.Databroker.DatabrokerPayments.OrderByDescending(p => p.PaymentDate).FirstOrDefault();

            
            if(dataBrokerPayment.PaymentStatusId == DataBrokerPaymentStatusIds.Paid && dataBrokerPayment.FinancialYearId == DataBrokerUser.Databroker.FinancialYearId)
            {
                return true;
            }

            return false;
        }

        //public bool IsPaidAndRegistered()
        //{
        //    return CanUseDeletionRequests();
        //}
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
