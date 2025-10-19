namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerKeyPreferencesUpdateDto
    {
        public Guid DataBrokerId {  get; set; }
        public List<DataBrokerKeyPreferenceDto> DataBrokerKeyPreferences { get; set; } = new List<DataBrokerKeyPreferenceDto>();
    }
}
