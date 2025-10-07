// ---------- Infrastructure: Log Handler (uses the same interface) ----------

using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Specialized;
using CPPA.Infrastructure.AzureDataLakeStorage;
using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CPPA.Infrastructure.AzureBlobStorage
{
    public class AzureBlobLogHandler : ILogMessageHandler
    {
        private readonly BlobContainerClient _container;
        private readonly ILogger<AzureBlobLogHandler> _logger;
        private readonly string _directory;

        public AzureBlobLogHandler(
            IOptions<AzureBlobStorageOptions> opts,
            ILogger<AzureBlobLogHandler> logger)
        {
            var o = opts.Value;
            _logger = logger;
            _directory = string.IsNullOrWhiteSpace(o.Directory)
                       ? ""
                       : o.Directory.TrimEnd('/');

            //// Create the container client once
            //_container = new BlobContainerClient(
            //    o.ConnectionString,
            //    o.ContainerName);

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

        public async Task HandleAsync(string messagePayload, CancellationToken cancellationToken)
        {
            // 1) Build the blob name: [directory/]yyyy-MM-dd.log
            var datePart = DateTime.UtcNow.ToString("yyyy-MM-dd");
            var blobName = string.IsNullOrWhiteSpace(_directory)
                         ? $"{datePart}.log"
                         : $"{_directory}/{datePart}.log";

            // 2) Get an AppendBlobClient for that blob
            var appendBlob = _container.GetAppendBlobClient(blobName);

            // 3) Ensure the blob exists (only the first time each day)
            if (!await appendBlob.ExistsAsync(cancellationToken))
            {
                await appendBlob.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
            }

            // 4) Convert payload to bytes and append
            var bytes = Encoding.UTF8.GetBytes(messagePayload + Environment.NewLine);
            using var stream = new MemoryStream(bytes);

            await appendBlob.AppendBlockAsync(stream, cancellationToken: cancellationToken);

            _logger.LogInformation(
                "Appended log entry to blob '{Container}/{BlobName}'",
                _container.Name, blobName);
        }
    }
}
