namespace CPPA.Infrastructure.AzureDataLakeStorage
{
    public sealed class DataPushOptions
    {
        public string ConnectionString { get; set; } = null!;
        public string ContainerName { get; set; } = null!;
        public string? Directory { get; set; }   
    }
}
