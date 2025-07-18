namespace CPPA.SharedKernel.Interfaces
{
    public interface IBlobStorageService
    {
        Task<IEnumerable<string>> ListFilesAsync(string prefix, CancellationToken cancellationToken);
        Task<Stream> DownloadAsync(string blobName, CancellationToken cancellationToken);
        Task UploadAsync(string blobName, Stream data, CancellationToken cancellationToken);
    }
}
