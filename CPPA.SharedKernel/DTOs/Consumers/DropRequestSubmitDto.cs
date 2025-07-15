using System;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class DropRequestSubmitDto
    {
        public Guid ConsumerGuid { get; set; }
        public bool IsAuthorizedAgent { get; set; }
    }
}