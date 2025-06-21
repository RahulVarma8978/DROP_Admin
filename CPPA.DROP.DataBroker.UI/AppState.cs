using System.Net.NetworkInformation;
using CPPA.DROP.DataBroker.UI.Services;
using CPPA.SharedKernel.DTOs.DataBrokers;
using Newtonsoft.Json;

namespace CPPA.DROP.DataBroker.UI
{
    public class AppState
    {
        public DataBrokerUserDto? DataBrokerUser { get; set; }

        public DataBrokerSnapshotDto? DataBrokerSnapshot { get; set; }

        public List<DataBrokerQuestionDto> DatabrokerQuestions { get; set; } = new();

        public List<DataBrokerQuestionAnswerDto> DatabrokerQuestionAnswers { get; set; } = new();

        public string Status { get; set; } = "Draft";

        public bool LoadedSavedAnswers = false;

        public int QuestionsYear = DateTime.Now.Year;

        public int CurrentStep = 1;

        // You can raise events if you want to notify UI on change
        public event Action? OnChange;

        public async Task LoadDatabroker(DataBrokerApiClient dataBorkerApiClient)
        {
            DataBrokerUser = await dataBorkerApiClient.GetDataBrokerUserAsync();

            if (DataBrokerUser?.Databroker?.Address != null)
                DataBrokerUser.Databroker.AddressFields = JsonConvert.DeserializeObject<DataBrokerAddressDto>(DataBrokerUser.Databroker.Address);

            OnChange?.Invoke();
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
    }
}
