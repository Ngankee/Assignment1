using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace Assignment1.Services
{
    public class BlobStorageService
    {
        private readonly BlobContainerClient _containerClient;

        public BlobStorageService(IConfiguration configuration)
        {
            string connectionString =
                configuration["AzureStorage:ConnectionString"]
                ?? throw new InvalidOperationException(
                    "Storage connection string is missing.");

            _containerClient = new BlobContainerClient(
                connectionString, "event-banners");
        }

        public async Task<string> UploadImageAsync(IFormFile file)
        {
            string fileName = Guid.NewGuid().ToString()
                + Path.GetExtension(file.FileName);

            var blobClient = _containerClient.GetBlobClient(fileName);

            using var stream = file.OpenReadStream();

            await blobClient.UploadAsync(stream, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = file.ContentType
                }
            });

            return blobClient.Uri.ToString();
        }
    }
}