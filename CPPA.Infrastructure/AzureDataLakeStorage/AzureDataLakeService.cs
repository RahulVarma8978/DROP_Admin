using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure;
using Azure.Storage.Files.DataLake;

namespace CPPA.Infrastructure.AzureDataLakeStorage
{
    public class AzureDataLakeService : IAzureDataLakeService
    {
        private readonly DataLakeServiceClient _serviceClient;
        private readonly string _fileSystemName;

        public AzureDataLakeService(IConfiguration config)
        {
            var connectionString = config["AzureDataLakeStorage:ConnectionString"];
            _fileSystemName = config["AzureDataLakeStorage:FileSystemName"];
            _serviceClient = new DataLakeServiceClient(connectionString); // need to implement
        }

        private DataLakeFileSystemClient GetFileSystem() =>
            _serviceClient.GetFileSystemClient(_fileSystemName);

        public async Task UploadLogFileAsync(string directoryPath, string fileName, Stream content, CancellationToken cancellationToken = default)
        {
            var fs = GetFileSystem();
            var dir = fs.GetDirectoryClient(directoryPath);
            await dir.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
            var file = dir.GetFileClient(fileName);
            await file.UploadAsync(content, overwrite: true, cancellationToken: cancellationToken);
        }

        public async Task AppendToLogFileAsync(string filePath, string logEntry, CancellationToken cancellationToken = default)
        {
            var fs = GetFileSystem();
            var file = fs.GetFileClient(filePath);
            await file.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

            var bytes = System.Text.Encoding.UTF8.GetBytes(logEntry);
            using var stream = new MemoryStream(bytes);
            var position = (await file.GetPropertiesAsync(cancellationToken: cancellationToken)).Value.ContentLength;
            await file.AppendAsync(stream, offset: position, cancellationToken: cancellationToken);
            await file.FlushAsync(position + bytes.Length, cancellationToken: cancellationToken);
        }

        public async Task<IReadOnlyList<string>> ListFilesAsync(string directoryPath, CancellationToken cancellationToken = default)
        {
            var fs = GetFileSystem();
            var dir = fs.GetDirectoryClient(directoryPath);
            var files = fs.GetPathsAsync(directoryPath, cancellationToken: cancellationToken);
            var list = new List<string>();
            await foreach (var path in files)
            {
                if ((bool)!path.IsDirectory.GetValueOrDefault())
                    list.Add(path.Name);
            }
            return list;
        }

        public async Task DeleteLogFileAsync(string filePath, CancellationToken cancellationToken = default)
        {
            var fs = GetFileSystem();
            var file = fs.GetFileClient(filePath);
            await file.DeleteIfExistsAsync(cancellationToken: cancellationToken);
        }
    }
}
