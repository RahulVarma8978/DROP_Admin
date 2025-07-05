namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerDeviceDto
    {
        public string DeviceIdentifier { get; set; } = default!;

        public Guid ConsumerGuid { get; set; }
        public Guid DeletionStatusId { get; set; }
        public DeletionStatusDto? DeletionStatus { get; set; }
        public ConsumerReadDto? Consumer { get; set; }
    }
}
