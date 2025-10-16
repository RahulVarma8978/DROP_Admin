using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.CpaaAdmin;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerActivityLog : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? ConsumerGuid { get; set; }

        public Guid? DropRequestId { get; set; }

        [Required]
        public string ActivityLog { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string ActivityType { get; set; } = null!;

        [Required]
        [StringLength(10)]
        public string ActivityBy { get; set; } = null!;

        [ForeignKey("ConsumerGuid")]
        public virtual Consumer? Consumer { get; set; }

        [ForeignKey("DropRequestId")]
        public virtual DropRequest? DropRequest { get; set; }
    }
}