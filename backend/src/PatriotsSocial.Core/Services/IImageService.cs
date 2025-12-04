namespace PatriotsSocial.Core.Services;

/// <summary>
/// Service interface for image storage and processing
/// </summary>
public interface IImageService
{
    /// <summary>
    /// Upload and resize profile picture to 400x400px
    /// Returns the URL to the stored image
    /// </summary>
    Task<string> UploadProfilePictureAsync(Stream imageStream, string fileName, string userId);
    
    /// <summary>
    /// Delete profile picture from storage
    /// </summary>
    Task DeleteProfilePictureAsync(string imageUrl);
}
