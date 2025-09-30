using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.Consumer
{
    public class Subscriptionemail : EntityBase
    {
        public int Id { get; set; }
        public string EmailAddress { get; set; }
        public bool Active { get; set; }
    }
}