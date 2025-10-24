using System;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerActivityLogDto
    {
        public Guid? ConsumerGuid { get; set; }
        public Guid? DropRequestId { get; set; }
        public required string ActivityLog { get; set; }
        public required string ActivityType { get; set; } 
        public required string ActivityBy { get; set; } 
        public required DateTime CreatedAt { get; set; }
    }
}