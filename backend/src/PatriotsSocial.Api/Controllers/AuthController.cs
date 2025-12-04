using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PatriotsSocial.Api.Models.Auth;
using PatriotsSocial.Api.Models.User;
using PatriotsSocial.Core.Services;

namespace PatriotsSocial.Api.Controllers;

/// <summary>
/// Controller for authentication operations: register, login, password reset
/// Rate-limited to prevent brute force attacks
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    /// <summary>
    /// Initialize authentication controller with auth service
    /// </summary>
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Register a new user account
    /// </summary>
    /// <param name="request">Registration data (email, username, password)</param>
    /// <returns>User profile and JWT token</returns>
    /// <response code="201">User created successfully</response>
    /// <response code="400">Validation failed (email/username already exists, invalid format)</response>
    /// <response code="429">Rate limit exceeded</response>
    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var (user, token) = await _authService.RegisterAsync(request.Email, request.Username, request.Password);

        var userProfile = new UserProfile
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            ProfilePictureUrl = user.ProfilePictureUrl,
            Bio = user.Bio,
            CreatedAt = user.CreatedAt
        };

        var response = new AuthResponse
        {
            User = userProfile,
            Token = token
        };

        return CreatedAtAction(nameof(Register), new { id = user.Id }, response);
    }

    /// <summary>
    /// Authenticate user with email and password
    /// </summary>
    /// <param name="request">Login credentials (email and password)</param>
    /// <returns>User profile and JWT token</returns>
    /// <response code="200">Login successful</response>
    /// <response code="401">Invalid credentials</response>
    /// <response code="429">Rate limit exceeded</response>
    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        Console.WriteLine("Login attempt for email: " + request.Email);

        var result = await _authService.LoginAsync(request.Email, request.Password);

        if (result == null)
        {
            Console.WriteLine("Longin result is null");
            return Unauthorized(new { message = "Invalid email or password" });
        }

        var (user, token) = result.Value;

        var userProfile = new UserProfile
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            ProfilePictureUrl = user.ProfilePictureUrl,
            Bio = user.Bio,
            CreatedAt = user.CreatedAt
        };

        var response = new AuthResponse
        {
            User = userProfile,
            Token = token
        };

        Console.WriteLine("Login successful for email: " + request.Email + ". User ID: " + user.Id + ". Username: " + user.Username);

        return Ok(response);
    }

    /// <summary>
    /// Initiate password reset process by sending reset email
    /// Always returns success to prevent email enumeration attacks
    /// </summary>
    /// <param name="request">Email address to send reset link to</param>
    /// <returns>Success message (even if email doesn't exist)</returns>
    /// <response code="200">Request processed (email sent if account exists)</response>
    /// <response code="429">Rate limit exceeded</response>
    [HttpPost("forgot-password")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        // Always return success to prevent email enumeration attacks
        await _authService.InitiatePasswordResetAsync(request.Email);
        return Ok(new { message = "If an account exists with this email, a password reset link has been sent." });
    }

    /// <summary>
    /// Reset user password using valid reset token from email
    /// </summary>
    /// <param name="request">Email, reset token, and new password</param>
    /// <returns>Success or error message</returns>
    /// <response code="200">Password reset successful</response>
    /// <response code="400">Invalid or expired token</response>
    /// <response code="429">Rate limit exceeded</response>
    [HttpPost("reset-password")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var success = await _authService.ResetPasswordAsync(request.Email, request.Token, request.NewPassword);
        
        if (!success)
        {
            return BadRequest(new { message = "Invalid or expired reset token" });
        }

        return Ok(new { message = "Password has been reset successfully" });
    }
}
