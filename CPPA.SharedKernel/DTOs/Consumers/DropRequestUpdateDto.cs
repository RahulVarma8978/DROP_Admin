using System;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class DropRequestUpdateDto
    {
        public Guid Id { get; set; }
        //public Guid ConsumerGuid { get; set; }
        public Guid DropRequestStatusId { get; set; }
        //public bool WithdrawRequest { get; set; }
    }
}