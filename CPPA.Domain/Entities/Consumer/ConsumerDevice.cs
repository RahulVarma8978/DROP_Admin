using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.CpaaAdmin;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerDevice : EntityBase
    {
        public Guid Id { get; set; }
        public string DeviceInfo { get; set; }
        public Guid ConsumerGuid { get; set; }
        public Guid DeletionStatusId { get; set; }
        [ForeignKey("ConsumerGuid")]
        public virtual Consumer Consumer { get; set; } = null!;
        [ForeignKey("DeletionStatusId")]
        public virtual DeletionStatus DeletionStatus { get; set; } = null!;
        
    }
}