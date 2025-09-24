using System.ComponentModel.DataAnnotations;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class DataUpload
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
        public int UpdatedRecordCount { get; set; }
        [Required]
        public int RejectedRecordCount { get; set; }
        [Required]
        public DateTime UploadedAt { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}