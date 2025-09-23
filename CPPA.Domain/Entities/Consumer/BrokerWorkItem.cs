using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Domain.Entities.Consumers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CPPA.Domain.Entities.Consumer
{
    public class BrokerWorkItem
    {
        [Key]
        public long WorkItemId { get; set; }
        public Guid BrokerId { get; set; }
        public Guid RequestId { get; set; }
        public byte ComboKind { get; set; }
        public long ComboId { get; set; }
        public byte Status { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? ExportedAtUtc { get; set; }
        public DateTime? RespondedAtUtc { get; set; }


        public DataBroker DataBroker { get; set; }
        public DropRequest DropRequest { get; set; }
    }
}