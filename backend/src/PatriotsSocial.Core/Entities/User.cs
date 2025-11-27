using Newtonsoft.Json;

namespace PatriotsSocial.Core.Entities;

/// <summary>
/// User entity representing a Patriots Social platform user
/// </summary>
public class User : IEntity
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;
    public string _etag { get; set; } = string.Empty;
    
    /// <summary>
    /// User's email address (unique identifier for login)
    /// </summary>
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// User's display username (unique, 3-20 alphanumeric characters + underscore)
    /// </summary>
    public string Username { get; set; } = string.Empty;
    
    /// <summary>
    /// BCrypt hashed password (never store plain text)
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;
    
    /// <summary>
    /// URL to user's profile picture in Azure Blob Storage (400x400px)
    /// </summary>
    public string? ProfilePictureUrl { get; set; }
    
    /// <summary>
    /// User's bio/description (max 500 characters)
    /// </summary>
    public string? Bio { get; set; }
    
    /// <summary>
    /// When the user account was created
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// When the user profile was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; }
    
    /// <summary>
    /// Soft delete flag - account marked for deletion
    /// </summary>
    public bool IsDeleted { get; set; }
    
    /// <summary>
    /// When the account was deleted (null if not deleted)
    /// </summary>
    public DateTime? DeletedAt { get; set; }
}
