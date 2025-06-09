namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerNameDto
    {
        public string FirstName { get; set; } = default!;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = default!;
        public string? Suffix { get; set; }
    }
}
