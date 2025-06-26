using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.CpaaAdmin;

namespace CPPA.Domain.Entities.Consumers
{
    public class ConsumerNamesDeletionStatus : EntityBase
    {
        public Guid Id { get; set; }
        public Guid RequestId { get; set; }
        public Guid DataBrokerId { get; set; }
        public string ConsumerName { get; set; } = null!;
        public Guid DeletionStatusId { get; set; }

        public DropRequest DropRequest { get; set; } = null!;
        public DataBroker DataBroker { get; set; } = null!;
        public DeletionStatus DeletionStatus { get; set; } = null!;
    }
}
