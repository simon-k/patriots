using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Core.Services;

/// <summary>
/// Service interface for user management operations
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Get user by ID
    /// </summary>
    Task<User?> GetByIdAsync(string userId);
    
    /// <summary>
    /// Update user profile (username, bio)
    /// </summary>
    Task<User> UpdateProfileAsync(string userId, string? username, string? bio);
    
    /// <summary>
    /// Update user profile picture URL
    /// </summary>
    Task<User> UpdateProfilePictureAsync(string userId, string profilePictureUrl);
    
    /// <summary>
    /// Soft delete user account
    /// </summary>
    Task DeleteAccountAsync(string userId);
}
