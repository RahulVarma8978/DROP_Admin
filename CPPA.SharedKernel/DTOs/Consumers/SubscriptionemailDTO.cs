using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class SubscriptionemailDTO
    {
        public int Id { get; set; }
        public string EmailAddress { get; set; }
        public bool Active { get; set; } = true;
    }
}