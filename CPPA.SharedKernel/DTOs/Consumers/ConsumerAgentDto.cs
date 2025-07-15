using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerAgentDto
    {
        public Guid Id { get; set; }
        public Guid ConsumerGuid { get; set; }
        public Guid RelationshipToIndividualId { get; set; }
        public string? BusinessName { get; set; }
    }
}
