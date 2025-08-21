namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class DataBrokerDeletionStatusCountDto
    {
        public Guid RequestId { get; set; }
        public int TotalDataBrokers { get; set; }

        public int TotalSelectedDataBrokers { get; set; }
        public int Exempted { get; set; }   
        public int Deleted { get; set; }    
        public int OptedOut { get; set; }   
        public int NotFound { get; set; }   
        public int Pending { get; set; }
    }
}
