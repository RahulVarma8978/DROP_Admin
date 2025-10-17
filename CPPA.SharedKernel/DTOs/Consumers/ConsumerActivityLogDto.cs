using System;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerActivityLogDto
    {
        public Guid? ConsumerGuid { get; set; }
        public Guid? DropRequestId { get; set; }
        public string ActivityLog { get; set; }
        public string ActivityType { get; set; } 
        public string ActivityBy { get; set; } 

    }
}