namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataExportDto
    {
        public string? RunId { get; set; }
        public DateTime? ExportedAt { get; set; }
        public int? RemainingRecordCount { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}