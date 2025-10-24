using System;
using System.ComponentModel.DataAnnotations;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerNotesDto
    {
        public Guid ConsumerGuid { get; set; }
        public Guid DropRequestId { get; set; }
        public string Notes { get; set; } = null!;
        public bool IsFlagged { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}