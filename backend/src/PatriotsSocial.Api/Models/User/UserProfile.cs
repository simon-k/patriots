namespace PatriotsSocial.Api.Models.User;

/// <summary>
/// User profile data transfer object
/// </summary>
public class UserProfile
{
    /// <summary>
    /// Unique user identifier (GUID)
    /// </summary>
    public string Id { get; set; } = string.Empty;
    
    /// <summary>
    /// User's email address
    /// </summary>
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// User's username (unique, 3-20 characters)
    /// </summary>
    public string Username { get; set; } = string.Empty;
    
    /// <summary>
    /// URL to user's profile picture in Azure Blob Storage (400x400px)
    /// </summary>
    public string? ProfilePictureUrl { get; set; }
    
    /// <summary>
    /// User's bio/description (max 500 characters)
    /// </summary>
    public string? Bio { get; set; }
    
    /// <summary>
    /// Account creation timestamp (UTC)
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
