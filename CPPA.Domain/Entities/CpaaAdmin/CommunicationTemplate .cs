using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class CommunicationTemplate : EntityBase
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [StringLength(100)]
        public string TemplateName { get; set; } = null!;

        [StringLength(200)]
        public string? Subject { get; set; }

        public string? Body { get; set; }

        public Guid StatusCodeId { get; set; }

        public bool IsActive { get; set; }

        public byte[] RowVersion { get; set; } = null!;

        [ForeignKey("StatusCodeId")]
        public virtual LookUpCode StatusCode { get; set; } = null!;
    }
}
