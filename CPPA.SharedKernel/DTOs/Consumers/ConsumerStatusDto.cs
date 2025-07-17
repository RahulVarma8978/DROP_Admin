using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerStatusDto
    {
        public Guid Id { get; set; }
        public int StatusDescription { get; set; }
    }
}
