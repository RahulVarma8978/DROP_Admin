using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class HppTokenRequest
    {
        public string Amount { get; set; }
        public string ReturnUrl { get; set; }
    }
}
