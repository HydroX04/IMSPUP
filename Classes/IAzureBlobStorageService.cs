using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace InventorySystem.Classes
{
    public interface IAzureBlobStorageService
    {
        string UploadFile(Stream fileStream, string fileName);
    }

    public class AzureBlobStorageService : IAzureBlobStorageService
    {
        private readonly string _connectionString;
        private readonly string _containerName;

        public AzureBlobStorageService(IConfiguration configuration)
        {
            _connectionString = configuration.GetValue<string>("AzureStorage:ConnectionString");
            _containerName = configuration.GetValue<string>("AzureStorage:ContainerName");
        }

        public string UploadFile(Stream fileStream, string fileName)
        {
            try
            {
                // Create a BlobServiceClient to interact with Azure Blob Storage
                var blobServiceClient = new BlobServiceClient(_connectionString);
                var blobContainerClient = blobServiceClient.GetBlobContainerClient(_containerName);

                // Ensure the container exists
                blobContainerClient.CreateIfNotExistsAsync();

                // Create a BlobClient to upload the file
                var blobClient = blobContainerClient.GetBlobClient(fileName);

                // Upload the file
                blobClient.Upload(fileStream, overwrite: true);

                // Return the URL of the uploaded blob
                return blobClient.Uri.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception("Error uploading file to Azure Blob Storage.", ex);
            }
        }
    }
}
