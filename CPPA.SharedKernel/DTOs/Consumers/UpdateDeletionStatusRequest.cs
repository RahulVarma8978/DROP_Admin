using System;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class UpdateDeletionStatusRequest
    {
        public Guid ItemId { get; set; }
        public Guid DeletionStatusId { get; set; }
        public string EntityType { get; set; } = default!;
    }
}