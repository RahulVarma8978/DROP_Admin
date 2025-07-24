namespace CPPA.Infrastructure.AzureDataLakeStorage
{
    public class DataUploadOptions
    {
        public string ConnectionString { get; set; } = String.Empty;
        public string ContainerName { get; set; } = String.Empty;
        public string Directory { get; set; } = String.Empty;
    }
}
