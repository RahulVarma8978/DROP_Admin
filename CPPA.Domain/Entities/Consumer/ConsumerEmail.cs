using CPPA.Domain.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerEmail : EntityBase
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = null!;

        public Guid ConsumerGuid { get; set; }

        public Guid DeletionStatusId { get; set; }

        [ForeignKey("ConsumerGuid")]
        public virtual Consumer Consumer { get; set; } = null!;

        [ForeignKey("DeletionStatusId")]
        public virtual DeletionStatus DeletionStatus { get; set; } = null!;
    }
}