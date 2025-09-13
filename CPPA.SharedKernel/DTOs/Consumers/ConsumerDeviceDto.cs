using CPPA.SharedKernel.DTOs.DataBrokers;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerDeviceDto
    {
        public Guid Id { get; set; }
        public string DeviceIdentifier { get; set; } = default!;

        public Guid ConsumerGuid { get; set; }
        public Guid DeletionStatusId { get; set; }
        public Guid CategoryId { get; set; }

        public DeletionStatusDto? DeletionStatus { get; set; }
        public VerificationStatus IsVerifiedStatus { get; set; } = VerificationStatus.UNVERIFIED;
        public Guid? DbId { get; set; }
        public bool ToDelete { get; set; } = false;
        public Guid? TempId { get; set; }
        public LookUpCodeReadDto? DeviceCategory { get; set; }
    }
}