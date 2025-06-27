using CPPA.Domain.Entities.Base;
using System;
using System.Collections.Generic;

namespace CPPA.Domain.Entities.Consumer
{
    public class Consumer : EntityBase
    {
        public Guid Id { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool IsAuthorizedAgent { get; set; }

        //public ICollection<ConsumerAgent> Agents { get; set; } = new List<ConsumerAgent>();
        //public ICollection<ConsumerName> Names { get; set; } = new List<ConsumerName>();
        //public ICollection<ConsumerEmail> Emails { get; set; } = new List<ConsumerEmail>();
        //public ICollection<ConsumerPhone> Phones { get; set; } = new List<ConsumerPhone>();
        //public ICollection<ConsumerDevice> Devices { get; set; } = new List<ConsumerDevice>();
        //public ICollection<ConsumerZipCode> ZipCodes { get; set; } = new List<ConsumerZipCode>();
    }
}
