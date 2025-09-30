namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerZipCodeDto
    {
        public Guid Id { get; set; }
        public string ZipCode { get; set; } = default!;
        public Guid ConsumerGuid { get; set; }
        public Guid DeletionStatusId { get; set; }
        public DeletionStatusDto? DeletionStatus { get; set; }
        public VerificationStatus IsVerifiedStatus { get; set; } = VerificationStatus.UNVERIFIED;
        public Guid? DbId { get; set; }
        public bool ToDelete { get; set; } = false;
        public Guid? TempId { get; set; }
    }

}
