using System.ComponentModel.DataAnnotations;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class DataAmend
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public Guid DataBrokerId { get; set; }
        [Required]
        public string RunId { get; set; } = null!;
        [Required]
        public string FileName { get; set; } = null!;
        [Required]
        public int TotalRecordCount { get; set; }
        [Required]
        public int AmendedRecordCount { get; set; }
        [Required]
        public int RejectedRecordCount { get; set; }
        [Required]
        public DateTime AmendedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        [Required]
        public Guid? Status { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
