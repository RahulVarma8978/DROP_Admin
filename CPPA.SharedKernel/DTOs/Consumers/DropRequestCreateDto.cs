using CPPA.SharedKernel.DTOs.DataBrokers;
using System;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class DropRequestCreateDto
    {
        public Guid DropRequestId { get; set; }
        public Guid ConsumerGuid { get; set; }
        public Guid DropRequestStatusId { get; set; }
        public StatusDto? Status { get; set; }
        public bool? SubmittedByAgent { get; set; }
        

    }
}