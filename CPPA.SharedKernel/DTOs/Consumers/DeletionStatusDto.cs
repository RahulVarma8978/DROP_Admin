using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class DeletionStatusDto
    {
        public Guid Id { get; set; }
        public string StatusDescription { get; set; } = default!;
    }
}
