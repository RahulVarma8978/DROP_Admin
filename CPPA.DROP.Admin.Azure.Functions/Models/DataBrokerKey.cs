namespace CPPA.DROP.Admin.Azure.Functions.Models
{
    public class DataBrokerKey
    {
        public Guid Id { get; set; }
        public Guid DataBrokerId { get; set; }
        public string? BrokerKey { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Guid StatusCodeId { get; set; }
        public byte[] RowVersion { get; set; } = null!;
        public virtual DataBroker DataBroker { get; set; } = null!;
        public virtual LookUpCode StatusCode { get; set; } = null!;
    }
}
