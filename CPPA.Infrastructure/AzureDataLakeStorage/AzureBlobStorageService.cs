using Azure.Storage.Blobs;
using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Options;

namespace CPPA.Infrastructure.AzureDataLakeStorage
{
    public class BlobStorageService : IBlobStorageService
    {
        private readonly BlobContainerClient _container;
        private readonly string _directory;

        public BlobStorageService(IOptions<DataUploadOptions> opts)
        {
            var o = opts.Value;
            _directory = string.IsNullOrWhiteSpace(o.Directory)
                ? string.Empty
                : o.Directory.TrimEnd('/');

            _container = new BlobContainerClient(
                o.ConnectionString,
                o.ContainerName);
            _container.CreateIfNotExists();
        }

        public async Task UploadAsync(string blobName, Stream data, CancellationToken cancellationToken)
        {
            data.Position = 0;
            var path = string.IsNullOrWhiteSpace(_directory)
                ? blobName
                : $"{_directory}/{blobName}";

            var blobClient = _container.GetBlobClient(path);
            await blobClient.UploadAsync(
                data, overwrite: true, cancellationToken);
        }

        public async Task<IEnumerable<string>> ListFilesAsync(string prefix, CancellationToken cancellationToken)
        {
            var results = new List<string>();
            var searchPrefix = string.IsNullOrWhiteSpace(_directory) ? prefix : $"{_directory}/{prefix}";
            await foreach (var blobItem in _container.GetBlobsAsync(prefix: searchPrefix, cancellationToken: cancellationToken))
            {
                var name = blobItem.Name;
                results.Add(string.IsNullOrWhiteSpace(_directory) ? name : name.Substring(_directory.Length + 1));
            }
            return results;
        }

        public async Task<Stream> DownloadAsync(string blobName, CancellationToken cancellationToken)
        {
            var path = string.IsNullOrWhiteSpace(_directory) ? blobName : $"{_directory}/{blobName}";
            var client = _container.GetBlobClient(path);
            var response = await client.DownloadAsync(cancellationToken);
            return response.Value.Content;
        }
    }
}
