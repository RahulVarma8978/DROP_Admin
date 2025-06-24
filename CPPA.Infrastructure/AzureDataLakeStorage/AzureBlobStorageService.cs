using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Specialized;
using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.Infrastructure.AzureDataLakeStorage
{
    public class AzureBlobStorageService : IAzureDataLakeService
    {
        private readonly BlobContainerClient _container;
        private readonly AzureBlobStorageOptions _opts;

        public AzureBlobStorageService(IOptions<AzureBlobStorageOptions> opts)
        {
            _opts = opts.Value;
            _container = new BlobContainerClient(
                _opts.ConnectionString,
                _opts.ContainerName);

            _container.CreateIfNotExists();
        }

        public async Task UploadLogFileAsync(string directoryPath, string fileName, Stream content, CancellationToken cancellationToken = default)
        {
            // directoryPath can be empty or e.g. "logs/critical"
            var blobName = string.IsNullOrWhiteSpace(directoryPath)
                ? fileName
                : $"{directoryPath.TrimEnd('/')}/{fileName}";

            var blob = _container.GetBlobClient(blobName);
            await blob.UploadAsync(content, overwrite: true, cancellationToken);
        }

        public async Task AppendToLogFileAsync(string filePath, string logEntry, CancellationToken cancellationToken = default)
        {
            // filePath = e.g. "logs/critical/2025-06-23.log"
            var appendBlob = _container.GetAppendBlobClient(filePath);

            // Create the append‐blob if it doesn't exist
            if (!await appendBlob.ExistsAsync(cancellationToken))
                await appendBlob.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

            // Append the new entry
            using var ms = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(logEntry));
            await appendBlob.AppendBlockAsync(ms, cancellationToken: cancellationToken);
        }

        public async Task<IReadOnlyList<string>> ListFilesAsync(string directoryPath, CancellationToken cancellationToken = default)
        {
            // lists blob names under a virtual folder
            var items = _container.GetBlobsAsync(prefix: directoryPath, cancellationToken: cancellationToken);
            var list = new List<string>();
            await foreach (var b in items)
                list.Add(b.Name);
            return list;
        }

        public async Task DeleteLogFileAsync(string filePath, CancellationToken cancellationToken = default)
        {
            var blob = _container.GetBlobClient(filePath);
            await blob.DeleteIfExistsAsync(cancellationToken: cancellationToken);
        }
    }
}
