namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerEmailDto
    {
        public string Email { get; set; } = default!;

        public Guid ConsumerGuid { get; set; }
        public Guid DeletionStatusId { get; set; }
        public DeletionStatusDto? DeletionStatus { get; set; }
        public ConsumerReadDto? Consumer { get; set; }
    }
}
