using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.CpaaAdmin;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerNotes : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid ConsumerGuid { get; set; }

        [Required]
        public Guid DropRequestId { get; set; }

        [Required]
        public string Notes { get; set; } = null!;

        [Required]
        public bool IsFlagged { get; set; }

        [ForeignKey("ConsumerGuid")]
        public virtual Consumer Consumer { get; set; } = null!;

        [ForeignKey("DropRequestId")]
        public virtual DropRequest DropRequest { get; set; } = null!;
    }
}