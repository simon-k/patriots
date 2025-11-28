using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PatriotsSocial.Core.Services;
 
namespace PatriotsSocial.Infrastructure.Email;

/// <summary>
/// Email service implementation using Azure Communication Services
/// </summary>
public class AzureEmailService : IEmailService
{
    private readonly ILogger<AzureEmailService> _logger;
    private readonly IConfiguration _configuration;
    private readonly string _fromEmail;
    private readonly string _resetUrlTemplate;

    public AzureEmailService(
        ILogger<AzureEmailService> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
        _fromEmail = configuration["Email:FromAddress"] ?? "noreply@patriots-social.com";
        _resetUrlTemplate = configuration["Email:ResetUrlTemplate"] ?? "https://patriots-social.com/reset-password?token={0}";
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string resetToken, string username)
    {
        try
        {
            var resetUrl = string.Format(_resetUrlTemplate, resetToken);
            
            var subject = "Reset Your Patriots Social Password";
            var htmlBody = $@"
                <html>
                <body style='font-family: Arial, sans-serif; color: #002244;'>
                    <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                        <h1 style='color: #C60C30;'>Password Reset Request</h1>
                        <p>Hi {username},</p>
                        <p>We received a request to reset your password for your Patriots Social account.</p>
                        <p>Click the link below to reset your password:</p>
                        <p style='margin: 30px 0;'>
                            <a href='{resetUrl}' 
                               style='background-color: #C60C30; color: white; padding: 12px 30px; 
                                      text-decoration: none; border-radius: 5px; display: inline-block;'>
                                Reset Password
                            </a>
                        </p>
                        <p>This link will expire in 1 hour.</p>
                        <p>If you didn't request this, please ignore this email.</p>
                        <p style='margin-top: 40px; color: #B0B7BC; font-size: 12px;'>
                            Patriots Social - Go Pats!
                        </p>
                    </div>
                </body>
                </html>";

            var textBody = $@"
Hi {username},

We received a request to reset your password for your Patriots Social account.

Click the link below to reset your password:
{resetUrl}

This link will expire in 1 hour.

If you didn't request this, please ignore this email.

Patriots Social - Go Pats!";

            // TODO: Implement actual Azure Communication Services email sending
            // For now, just log (placeholder for actual implementation)
            _logger.LogInformation(
                "Password reset email would be sent to {Email} with token {Token}",
                toEmail,
                resetToken);

            // In production, this would use Azure.Communication.Email SDK:
            // var emailClient = new EmailClient(connectionString);
            // await emailClient.SendAsync(
            //     WaitUntil.Started,
            //     _fromEmail,
            //     toEmail,
            //     subject,
            //     htmlBody,
            //     textBody);

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send password reset email to {Email}", toEmail);
            throw;
        }
    }

    public async Task SendWelcomeEmailAsync(string toEmail, string username)
    {
        try
        {
            var subject = "Welcome to Patriots Social!";
            var htmlBody = $@"
                <html>
                <body style='font-family: Arial, sans-serif; color: #002244;'>
                    <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                        <h1 style='color: #C60C30;'>Welcome to Patriots Social!</h1>
                        <p>Hi {username},</p>
                        <p>Thanks for joining our community of New England Patriots fans!</p>
                        <p>You can now:</p>
                        <ul>
                            <li>Create posts and share your thoughts</li>
                            <li>Reply to discussions</li>
                            <li>React with emojis</li>
                            <li>Connect with fellow Patriots fans</li>
                        </ul>
                        <p style='margin-top: 40px; color: #B0B7BC; font-size: 12px;'>
                            Patriots Social - Go Pats!
                        </p>
                    </div>
                </body>
                </html>";

            var textBody = $@"
Hi {username},

Thanks for joining our community of New England Patriots fans!

You can now:
- Create posts and share your thoughts
- Reply to discussions
- React with emojis
- Connect with fellow Patriots fans

Patriots Social - Go Pats!";

            _logger.LogInformation("Welcome email would be sent to {Email}", toEmail);

            // TODO: Implement actual Azure Communication Services email sending
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send welcome email to {Email}", toEmail);
            // Don't throw - welcome email is not critical
        }
    }
}
