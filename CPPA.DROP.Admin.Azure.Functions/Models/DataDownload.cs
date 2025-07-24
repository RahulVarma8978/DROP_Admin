namespace CPPA.DROP.Admin.Azure.Functions.Models
{
    public class DataDownload
    {
        public Guid Id { get; set; }
        public Guid DataBrokerKeyId { get; set; }
        public Guid StatusId { get; set; }
        public DateTime? DownloadAt { get; set; }
        public DataBrokerKey DataBrokerKey { get; set; } = null!;
        public Status Status { get; set; } = null!;
    }
}
