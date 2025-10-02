using System.ComponentModel.DataAnnotations;

namespace CPPA.DROP.Admin.Azure.Functions.Models
{
    public class DataExport
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public Guid DataBrokerId { get; set; }
        [Required]
        public string RunId { get; set; } = null!;
        [Required]
        public int ExportedRecordCount { get; set; }
        [Required]
        public DateTime ExportedAt { get; set; }
        public DateTime? DownloadedAt { get; set; }
        public byte[] RowVersion { get; set; } = null!;
    }
}
