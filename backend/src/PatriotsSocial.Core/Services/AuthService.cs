using System.Security.Cryptography;
using PatriotsSocial.Core.Entities;
using PatriotsSocial.Core.Repositories;

namespace PatriotsSocial.Core.Services;

/// <summary>
/// Authentication service implementation with BCrypt password hashing
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly Dictionary<string, (string Email, string Token, DateTime Expiry)> _resetTokens = new();

    public AuthService(
        IUserRepository userRepository, 
        ITokenService tokenService,
        IEmailService emailService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _emailService = emailService;
    }

    /// <summary>
    /// Register a new user with email, username, and password
    /// </summary>
    public async Task<(User User, string Token)> RegisterAsync(string email, string username, string password)
    {
        // Check if email already exists
        if (await _userRepository.EmailExistsAsync(email))
        {
            throw new InvalidOperationException("Email already exists");
        }

        // Check if username already exists
        if (await _userRepository.UsernameExistsAsync(username))
        {
            throw new InvalidOperationException("Username already exists");
        }

        // Create new user
        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            Email = email.ToLowerInvariant(),
            Username = username,
            PasswordHash = HashPassword(password),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        await _userRepository.CreateAsync(user, user.Id);

        // Generate JWT token
        var token = _tokenService.GenerateToken(user.Id, user.Email, user.Username);

        return (user, token);
    }

    /// <summary>
    /// Authenticate user with email and password
    /// </summary>
    public async Task<(User User, string Token)?> LoginAsync(string email, string password)
    {
        Console.WriteLine($"[AuthService] LoginAsync called with email: {email}");
        var user = await _userRepository.GetByEmailAsync(email.ToLowerInvariant());

        if (user == null)
        {
            Console.WriteLine($"[AuthService] User not found for email: {email}");
            return null;
        }
        
        if (user.IsDeleted)
        {
            Console.WriteLine($"[AuthService] User is deleted for email: {email}");
            return null;
        }

        Console.WriteLine($"[AuthService] User found: {user.Username}, verifying password...");
        if (!VerifyPassword(password, user.PasswordHash))
        {
            Console.WriteLine($"[AuthService] Password verification failed for email: {email}");
            return null;
        }

        Console.WriteLine($"[AuthService] Password verified successfully for email: {email}");
        // Generate JWT token
        var token = _tokenService.GenerateToken(user.Id, user.Email, user.Username);

        return (user, token);
    }

    /// <summary>
    /// Verify password against stored hash using BCrypt
    /// </summary>
    public bool VerifyPassword(string password, string passwordHash)
    {
        return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }

    /// <summary>
    /// Hash password using BCrypt with work factor 12
    /// </summary>
    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
    }

    /// <summary>
    /// Initiate password reset process by generating a reset token
    /// </summary>
    public async Task<string> InitiatePasswordResetAsync(string email)
    {
        var user = await _userRepository.GetByEmailAsync(email.ToLowerInvariant());
        
        if (user == null || user.IsDeleted)
        {
            // Don't reveal if user exists for security reasons
            // Just return a token that won't work
            return GenerateResetToken();
        }

        var resetToken = GenerateResetToken();
        var expiry = DateTime.UtcNow.AddHours(1);

        // Store token in memory (in production, use database or cache)
        _resetTokens[email.ToLowerInvariant()] = (email, resetToken, expiry);

        // Send reset email
        await _emailService.SendPasswordResetEmailAsync(email, resetToken, user.Username);

        return resetToken;
    }

    /// <summary>
    /// Reset user password using valid reset token
    /// </summary>
    public async Task<bool> ResetPasswordAsync(string email, string resetToken, string newPassword)
    {
        var normalizedEmail = email.ToLowerInvariant();
        
        // Check if token exists and is valid
        if (!_resetTokens.TryGetValue(normalizedEmail, out var tokenData))
        {
            return false;
        }

        if (tokenData.Token != resetToken || tokenData.Expiry < DateTime.UtcNow)
        {
            // Remove expired token
            _resetTokens.Remove(normalizedEmail);
            return false;
        }

        var user = await _userRepository.GetByEmailAsync(normalizedEmail);
        
        if (user == null || user.IsDeleted)
        {
            _resetTokens.Remove(normalizedEmail);
            return false;
        }

        // Update password
        user.PasswordHash = HashPassword(newPassword);
        user.UpdatedAt = DateTime.UtcNow;
        
        await _userRepository.UpdateAsync(user, user.Id);

        // Remove used token
        _resetTokens.Remove(normalizedEmail);

        return true;
    }

    private static string GenerateResetToken()
    {
        var randomBytes = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }
        return Convert.ToBase64String(randomBytes);
    }
}
