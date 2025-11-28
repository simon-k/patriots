using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PatriotsSocial.Api.Models.Auth;
using PatriotsSocial.Api.Models.User;
using PatriotsSocial.Core.Services;

namespace PatriotsSocial.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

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

    [HttpPost("forgot-password")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        // Always return success to prevent email enumeration attacks
        await _authService.InitiatePasswordResetAsync(request.Email);
        return Ok(new { message = "If an account exists with this email, a password reset link has been sent." });
    }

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
