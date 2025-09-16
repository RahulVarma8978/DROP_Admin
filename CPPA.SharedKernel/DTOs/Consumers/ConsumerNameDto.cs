namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerNameDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = default!;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = default!;
        public string? Suffix { get; set; }
        public Guid ConsumerGuid { get; set; }
        public Guid DeletionStatusId { get; set; }
        public DeletionStatusDto? DeletionStatus { get; set; }
        public VerificationStatus IsVerifiedStatus { get; set; } = VerificationStatus.UNVERIFIED;
        public Guid? DbId { get; set; }
        public bool ToDelete { get; set; } = false;
        public Guid? TempId { get; set; }
    }
}
