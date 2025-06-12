using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class LookUpCodeReadDto
    {
        public Guid Id { get; set; }
        public string CodeName { get; set; } = null!;
    }
}
