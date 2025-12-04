using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Core.Services;

/// <summary>
/// Service interface for authentication operations
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Register a new user with email, username, and password
    /// </summary>
    Task<(User User, string Token)> RegisterAsync(string email, string username, string password);
    
    /// <summary>
    /// Authenticate user with email and password
    /// </summary>
    Task<(User User, string Token)?> LoginAsync(string email, string password);
    
    /// <summary>
    /// Verify password against stored hash
    /// </summary>
    bool VerifyPassword(string password, string passwordHash);
    
    /// <summary>
    /// Hash password using BCrypt
    /// </summary>
    string HashPassword(string password);
    
    /// <summary>
    /// Initiate password reset process by generating a reset token
    /// </summary>
    Task<string> InitiatePasswordResetAsync(string email);
    
    /// <summary>
    /// Reset user password using valid reset token
    /// </summary>
    Task<bool> ResetPasswordAsync(string email, string resetToken, string newPassword);
}

/// <summary>
/// Service interface for JWT token operations
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Generate JWT token for authenticated user
    /// </summary>
    string GenerateToken(string userId, string email, string username);
    
    /// <summary>
    /// Validate JWT token
    /// </summary>
    bool ValidateToken(string token);
}
