using CPPA.Domain.Entities.Base;
using System;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerName : EntityBase
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? MiddleName { get; set; }
        public string? Suffix { get; set; }

        public Guid ConsumerGuid { get; set; }
        public Guid DeletionStatusId { get; set; }
        //public Consumer Consumer { get; set; }
    }
}
