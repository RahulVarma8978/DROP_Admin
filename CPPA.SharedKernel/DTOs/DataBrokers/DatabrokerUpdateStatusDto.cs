using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DatabrokerUpdateStatusDto
    {
        public required Guid DatabrokerId { get; set; }
        public required Guid DatabrokerStatus { get; set; }

    }
}
