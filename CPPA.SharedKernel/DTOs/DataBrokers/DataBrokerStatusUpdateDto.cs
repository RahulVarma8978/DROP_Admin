using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerStatusUpdateDto
    {
        public Guid Id { get; set; }
        //public Guid StatusCodeId { get; set; }
        public string NewCodeName { get; set; } = null!;
    }

}
