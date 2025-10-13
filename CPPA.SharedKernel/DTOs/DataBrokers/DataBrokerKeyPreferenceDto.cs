namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerKeyPreferenceDto
    {
        public Guid? Id { get; set; }
        public Guid DataBrokerId { get; set; }
        public Guid? DataBrokerKeyId { get; set; }
        public Guid DataPreferenceCodeId { get; set; }
    }
}
