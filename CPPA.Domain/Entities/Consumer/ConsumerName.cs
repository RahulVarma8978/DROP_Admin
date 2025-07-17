using CPPA.Domain.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerName : EntityBase
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? MiddleName { get; set; }
        public string? Suffix { get; set; }
        public Guid ConsumerGuid { get; set; }
        public Guid DeletionStatusId { get; set; }
        [ForeignKey("ConsumerGuid")]
        public virtual Consumer Consumer { get; set; } = null!;
        [ForeignKey("DeletionStatusId")]
        public virtual DeletionStatus DeletionStatus { get; set; } = null!;
    }
}