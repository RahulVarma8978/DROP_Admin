using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.Consumer;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    [Table("DataDownload", Schema = "dbo")]
    public class DataDownload : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid DataBrokerKeyId { get; set; }

        [Required]
        public Guid StatusId { get; set; }
        public DateTime? DownloadAt { get; set; }

        // Navigation
        [ForeignKey(nameof(DataBrokerKeyId))]
        public DataBrokerKey DataBrokerKey { get; set; } = null!;

        [ForeignKey(nameof(StatusId))]
        public Status Status { get; set; } = null!;
    }

    public class DownloadStatusIds
    {
        public static readonly Guid ReadyForExport = new Guid("0A71A7F7-E89D-4AB8-9280-34C4C5D11012");
        public static readonly Guid ExportingData = new Guid("4CCD9DD7-E24C-4C1B-B3D9-5E744CB3FC5C");
        public static readonly Guid ExportFailed = new Guid("60F741F8-71D3-430D-A4B7-C82EDBA99EA8");
        public static readonly Guid ReadyForDownload = new Guid("FD2BA2A3-C8E5-49F8-920E-13F20B4A32D9");
        public static readonly Guid DownloadCompleted = new Guid("F765845C-C39C-45B3-9587-8DF106E4F9F5");
    }
}
