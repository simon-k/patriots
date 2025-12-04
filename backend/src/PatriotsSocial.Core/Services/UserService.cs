using PatriotsSocial.Core.Entities;
using PatriotsSocial.Core.Repositories;

namespace PatriotsSocial.Core.Services;

/// <summary>
/// User service implementation for profile management
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    public async Task<User?> GetByIdAsync(string userId)
    {
        return await _userRepository.GetByIdAsync(userId, userId);
    }

    /// <summary>
    /// Update user profile (username, bio)
    /// </summary>
    public async Task<User> UpdateProfileAsync(string userId, string? username, string? bio)
    {
        var user = await GetByIdAsync(userId);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {userId} not found");
        }

        // Update username if provided and check uniqueness
        if (!string.IsNullOrWhiteSpace(username) && username != user.Username)
        {
            if (await _userRepository.UsernameExistsAsync(username))
            {
                throw new InvalidOperationException("Username already exists");
            }
            user.Username = username;
        }

        // Update bio if provided
        if (bio != null)
        {
            user.Bio = bio;
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user, user.Id);

        return user;
    }

    /// <summary>
    /// Update user profile picture URL
    /// </summary>
    public async Task<User> UpdateProfilePictureAsync(string userId, string profilePictureUrl)
    {
        var user = await GetByIdAsync(userId);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {userId} not found");
        }

        user.ProfilePictureUrl = profilePictureUrl;
        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user, user.Id);

        return user;
    }

    /// <summary>
    /// Soft delete user account
    /// </summary>
    public async Task DeleteAccountAsync(string userId)
    {
        var user = await GetByIdAsync(userId);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {userId} not found");
        }

        user.IsDeleted = true;
        user.DeletedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user, user.Id);
    }
}
