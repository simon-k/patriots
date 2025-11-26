using Microsoft.AspNetCore.Mvc;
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
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request.Email, request.Password);

        if (result == null)
        {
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

        return Ok(response);
    }
}
