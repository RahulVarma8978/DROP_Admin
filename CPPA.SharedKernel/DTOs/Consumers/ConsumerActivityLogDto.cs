using System;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerActivityLogDto
    {
        public Guid Id { get; set; }
        public Guid? ConsumerGuid { get; set; }
        public Guid? DropRequestId { get; set; }
        public string ActivityLog { get; set; } = default!;
        public string ActivityType { get; set; } = default!;
        public string ActivityBy { get; set; } = default!;
        public string CreatedBy { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}