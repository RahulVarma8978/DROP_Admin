namespace CPPA.DROP.Admin.Azure.Functions.Models
{
    public class Status
    {
        public Guid Id { get; set; }
        public string StatusDescription { get; set; } = null!;
        public Guid StatusTypeId { get; set; }
    }
}
