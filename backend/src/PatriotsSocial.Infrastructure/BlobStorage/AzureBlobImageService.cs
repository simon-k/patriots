using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using PatriotsSocial.Core.Services;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace PatriotsSocial.Infrastructure.BlobStorage;

/// <summary>
/// Azure Blob Storage implementation for image upload and processing
/// </summary>
public class AzureBlobImageService : IImageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly string _containerName;

    public AzureBlobImageService(string connectionString, string containerName)
    {
        _blobServiceClient = new BlobServiceClient(connectionString);
        _containerName = containerName;
    }

    /// <summary>
    /// Upload and resize profile picture to 400x400px
    /// Returns the URL to the stored image
    /// </summary>
    public async Task<string> UploadProfilePictureAsync(Stream imageStream, string fileName, string userId)
    {
        // Load and resize image to 400x400px
        using var image = await Image.LoadAsync(imageStream);
        image.Mutate(x => x.Resize(new ResizeOptions
        {
            Size = new Size(400, 400),
            Mode = ResizeMode.Crop
        }));

        // Save to memory stream with JPEG format
        using var outputStream = new MemoryStream();
        await image.SaveAsync(outputStream, new JpegEncoder { Quality = 90 });
        outputStream.Position = 0;

        // Upload to Azure Blob Storage
        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

        var blobName = $"profile-pictures/{userId}/{Guid.NewGuid()}-{fileName}";
        var blobClient = containerClient.GetBlobClient(blobName);

        await blobClient.UploadAsync(outputStream, new BlobHttpHeaders
        {
            ContentType = "image/jpeg"
        });

        return blobClient.Uri.ToString();
    }

    /// <summary>
    /// Delete profile picture from storage
    /// </summary>
    public async Task DeleteProfilePictureAsync(string imageUrl)
    {
        var uri = new Uri(imageUrl);
        var blobName = uri.AbsolutePath.TrimStart('/').Substring(_containerName.Length + 1);

        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        await blobClient.DeleteIfExistsAsync();
    }
}
