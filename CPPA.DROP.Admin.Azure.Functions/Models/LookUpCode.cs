namespace CPPA.DROP.Admin.Azure.Functions.Models
{
    public class LookUpCode
    {
        public Guid Id { get; set; }
        public string CodeName { get; set; } = null!;
        public string? Description { get; set; }
    }
}
