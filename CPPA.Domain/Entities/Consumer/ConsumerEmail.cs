using CPPA.Domain.Entities.Base;
using System;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerEmail : EntityBase
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public Guid ConsumerGuid { get; set; }
        public Guid DeletionStatusId { get; set; }

        //public Consumer Consumer { get; set; }
    }
}
