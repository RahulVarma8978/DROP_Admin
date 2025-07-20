using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DropRequestStatusDto
    {
        public Guid Id { get; set; }
        public Guid DropRequestId { get; set; }
        public Guid DataBrokerId { get; set; }
        public Guid DropRequestStatusId { get; set; } // FK to Status.Id

        public string? DatabrokerComments { get; set; }
        public string? DataBrokerName { get; set; }
        public DateTime DateUpdated { get; set; }
    }
}
