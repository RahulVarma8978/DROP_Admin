using CPPA.Domain.Entities.Base;
using System;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerZipCode : EntityBase
    {
        public Guid Id { get; set; }
        public string ZipCode { get; set; }
        public Guid ConsumerGuid { get; set; }
        public Guid DeletionStatusId { get; set; }
        //public Consumer Consumer { get; set; }
    }
}
