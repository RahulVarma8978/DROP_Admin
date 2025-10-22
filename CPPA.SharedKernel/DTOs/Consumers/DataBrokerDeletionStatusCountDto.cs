namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class DataBrokerDeletionStatusCountDto
    {
        public Guid RequestId { get; set; }
        public int TotalDataBrokers { get; set; }
        public int Exempted { get; set; }
        public int Deleted { get; set; }
        public int OptedOut { get; set; }
        public int NotFound { get; set; }
        public int Pending { get; set; }
        public string DropStatus { get; set; }
        public string? DateUpdated { get; set; }
        public List<DataBrokerDeletionStatusDetails> details { get; set; }
    }

    public class DataBrokerDeletionStatusDetails
    {
        public string DatabrokerName { get; set; }
        public string DeletionStatus { get; set; }
        public DateTime DateUpdated { get; set; }
    }

}
