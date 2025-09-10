using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.CpaaAdmin;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerMAID : EntityBase
    {
        public Guid Id { get; set; }
        public string MAID { get; set; }
        public Guid ConsumerGuid { get; set; }
        public Guid DeletionStatusId { get; set; }
        [ForeignKey("ConsumerGuid")]
        public virtual Consumer Consumer { get; set; } = null!;
        [ForeignKey("DeletionStatusId")]
        public virtual DeletionStatus DeletionStatus { get; set; } = null!;
    }
}
