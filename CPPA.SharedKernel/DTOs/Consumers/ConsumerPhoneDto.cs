namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerPhoneDto
    {
        public Guid Id { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public string PhoneCode { get; set; } = "US";
        public Guid ConsumerGuid { get; set; }
        public Guid DeletionStatusId { get; set; }
        public DeletionStatusDto? DeletionStatus { get; set; }
        public bool IsVerified { get; set; } = false;
        public DateTime? VerifiedAt { get; set; }
        public VerificationStatus IsVerifiedStatus { get; set; } = VerificationStatus.UNVERIFIED;

        public bool isDuplicate { get; set; } = false;
        public Guid? DbId { get; set; }
        public bool ToDelete { get; set; } = false;
        public Guid? TempId { get; set;}
    }
}
