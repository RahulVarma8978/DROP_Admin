using CPPA.Domain.Entities.Base;
using System;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerDevice : EntityBase
    {
        public Guid Id { get; set; }
        public string DeviceIdentifier { get; set; }

        public Guid ConsumerId { get; set; }
        public Consumer Consumer { get; set; }
    }
}
