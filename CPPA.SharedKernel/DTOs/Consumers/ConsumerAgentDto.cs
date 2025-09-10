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
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? BusinessName { get; set; }
        public bool IsActive { get; set; } = true;
    }
}