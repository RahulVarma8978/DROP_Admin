using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class ElavonConfigDto
    {
        public string MerchantId { get; set; }
        public string UserId { get; set; }
        public string Pin { get; set; }
        public string ApiUrl { get; set; }
        public string PaymentUrl { get; set; }
        public string ReturnUrl { get; set; }
    }
}
