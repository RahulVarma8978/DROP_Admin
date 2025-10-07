using Azure;
using Azure.Core;
using Azure.Identity;
using Azure.Messaging.ServiceBus;
using Azure.Storage;
using Azure.Storage.Blobs;
using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Options;

namespace CPPA.Infrastructure.AzureDataLakeStorage
{
    public class AzureBlobStorageService : IBlobStorageService
    {
        private readonly BlobContainerClient _container;
        private readonly string _directory;

        public AzureBlobStorageService(IOptions<DataUploadOptions> opts)
        {
            var o = opts.Value;
            _directory = string.IsNullOrWhiteSpace(o.Directory)
                ? string.Empty
                : o.Directory.TrimEnd('/');



            // Check if "ConnectionString" is a namespace or a full connection string

            // In the "AzureDataLakeStorage" section, we're configuring either of these for the "ConnectionString" property:
            // 1) A full connection string that starts with "defaultendpointsprotocol=..."
            // 2) A full container uri like "https://<your-storage-account-name>.blob.core.windows.net" (in which case we use DefaultAzureCredential)
            // Until we have a better way to distinguish, we'll just check if it starts with "defaultendpointsprotocol="

            // IMPORTANT: For local development, use a full connection string (you shouldn't need to modify any user secrets)
            // TODO: Setup the managed identity for this service for local credentials

            if (o.ConnectionString.ToLower().StartsWith("defaultendpointsprotocol="))
            {
                // Full connection string provided
                _container = new BlobContainerClient(
                o.ConnectionString,
                o.ContainerName);
            }
            else
            {
                // Managed Identity or other Azure credentials mode
                var credential = new ManagedIdentityCredential();
                var containerUri = new Uri($"{o.ConnectionString.TrimEnd('/')}/{o.ContainerName}");
                _container = new BlobContainerClient(containerUri, credential);
            }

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
