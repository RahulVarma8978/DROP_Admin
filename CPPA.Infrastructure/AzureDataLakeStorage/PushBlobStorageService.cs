using Azure.Storage.Blobs;
using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Options;

namespace CPPA.Infrastructure.AzureDataLakeStorage
{
    public class PushBlobStorageService : IBlobStorageService
    {
        private readonly BlobContainerClient _container;
        private readonly string _dir;

        public PushBlobStorageService(IOptions<DataPushOptions> opts)
        {
            var o = opts.Value;
            _dir = string.IsNullOrWhiteSpace(o.Directory) ? string.Empty : o.Directory.TrimEnd('/');

            _container = new BlobContainerClient(o.ConnectionString, o.ContainerName);
            _container.CreateIfNotExists();
        }

        public async Task UploadAsync(string blobName, Stream data, CancellationToken cancellationToken)
        {
            data.Position = 0;
            var path = string.IsNullOrWhiteSpace(_dir) ? blobName : $"{_dir}/{blobName}";
            var blobClient = _container.GetBlobClient(path);
            await blobClient.UploadAsync(data, overwrite: true, cancellationToken);
        }

        public async Task<IEnumerable<string>> ListFilesAsync(string prefix, CancellationToken cancellationToken)
        {
            var results = new List<string>();
            var searchPrefix = string.IsNullOrWhiteSpace(_dir) ? prefix : $"{_dir}/{prefix}";

            await foreach (var blobItem in _container.GetBlobsAsync(prefix: searchPrefix, cancellationToken: cancellationToken))
            {
                var name = blobItem.Name;
                results.Add(string.IsNullOrWhiteSpace(_dir) ? name : name.Substring(_dir.Length + 1));
            }
            return results;
        }

        public async Task<Stream> DownloadAsync(string blobName, CancellationToken cancellationToken)
        {
            var path = string.IsNullOrWhiteSpace(_dir) ? blobName : $"{_dir}/{blobName}";
            var client = _container.GetBlobClient(path);
            var response = await client.DownloadAsync(cancellationToken);
            return response.Value.Content;
        }
    }
}
