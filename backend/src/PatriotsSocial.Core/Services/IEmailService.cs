using System.Threading.Tasks;

namespace PatriotsSocial.Core.Services;

/// <summary>
/// Service for sending emails (password reset, notifications, etc.)
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Sends a password reset email with a reset token
    /// </summary>
    /// <param name="toEmail">Recipient email address</param>
    /// <param name="resetToken">Password reset token</param>
    /// <param name="username">User's username for personalization</param>
    Task SendPasswordResetEmailAsync(string toEmail, string resetToken, string username);
    
    /// <summary>
    /// Sends a welcome email to newly registered users
    /// </summary>
    /// <param name="toEmail">Recipient email address</param>
    /// <param name="username">User's username</param>
    Task SendWelcomeEmailAsync(string toEmail, string username);
}
