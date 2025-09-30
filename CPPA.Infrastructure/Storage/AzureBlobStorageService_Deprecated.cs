using CPPA.SharedKernel.Interfaces;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Threading.Tasks;

// Deprecated - use AzureDataLakeStorage/AzureBlobStorageService.cs instead, possibly delete this file in the future

//namespace CPPA.Infrastructure.Storage
//{
//    public class AzureBlobStorageService : IFileStorageService
//    {
//        private readonly BlobServiceClient _blobServiceClient;

//        public AzureBlobStorageService(IConfiguration configuration)
//        {
//            var connectionString = configuration.GetConnectionString("AzureBlobStorage");
//            _blobServiceClient = new BlobServiceClient(connectionString);
//        }

//        public async Task<string> UploadAsync(Stream fileStream, string fileName, string containerName)
//        {
//            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
//            await containerClient.CreateIfNotExistsAsync();
//            var blobClient = containerClient.GetBlobClient(fileName);
//            await blobClient.UploadAsync(fileStream, overwrite: true);

//            return blobClient.Uri.ToString();
//        }

//        public async Task<Stream> DownloadAsync(string fileName, string containerName)
//        {
//            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
//            var blobClient = containerClient.GetBlobClient(fileName);

//            var downloadInfo = await blobClient.DownloadAsync();
//            return downloadInfo.Value.Content;
//        }

//        public async Task DeleteAsync(string fileName, string containerName)
//        {
//            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
//            var blobClient = containerClient.GetBlobClient(fileName);

//            await blobClient.DeleteIfExistsAsync();
//        }
//    }
//}
