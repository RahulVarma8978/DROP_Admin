namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataDownloadStatusDto
    {
        public Guid Id { get; set; }
        public Guid DataBrokerKeyId { get; set; }
        public Guid StatusId { get; set; }
        public DateTime? DownloadAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public byte[]? RowVersion { get; set; }
        public DataBrokerKeyDto DataBrokerKey { get; set; } = null!;

        //public Status Status { get; set; } = null!;
    }
}
