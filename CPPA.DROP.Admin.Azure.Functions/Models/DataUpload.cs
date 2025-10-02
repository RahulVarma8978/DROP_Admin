using System.ComponentModel.DataAnnotations;

namespace CPPA.DROP.Admin.Azure.Functions.Models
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
        public DateTime? ProcessedAt { get; set; }
        [Required]
        public Guid? Status { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }

    public class DataUploadStatusCodeIds
    {
        public static readonly Guid uploaded = new Guid("9638A8FE-6A42-4431-91EE-949EC286D88B");
        public static readonly Guid processing = new Guid("3D85049A-37CD-486B-8451-F7051F78A652");
        public static readonly Guid processed = new Guid("B6C7EA73-C7FF-4A3E-9356-F77ECB74CFAF");
        public static readonly Guid failed = new Guid("67AC77F2-68DF-49C7-B31C-0ACA740C65FA");
    }
}
