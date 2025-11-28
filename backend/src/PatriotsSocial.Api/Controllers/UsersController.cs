using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PatriotsSocial.Api.Models.User;
using PatriotsSocial.Core.Services;

namespace PatriotsSocial.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IImageService _imageService;

    public UsersController(IUserService userService, IImageService imageService)
    {
        _userService = userService;
        _imageService = imageService;
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User ID not found in token");
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = GetCurrentUserId();
        var user = await _userService.GetByIdAsync(userId);

        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        var userProfile = new UserProfile
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            ProfilePictureUrl = user.ProfilePictureUrl,
            Bio = user.Bio,
            CreatedAt = user.CreatedAt
        };

        return Ok(userProfile);
    }

    [HttpPatch("me")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var userId = GetCurrentUserId();

        try
        {
            var updatedUser = await _userService.UpdateProfileAsync(userId, request.Username, request.Bio);

            var userProfile = new UserProfile
            {
                Id = updatedUser.Id,
                Email = updatedUser.Email,
                Username = updatedUser.Username,
                ProfilePictureUrl = updatedUser.ProfilePictureUrl,
                Bio = updatedUser.Bio,
                CreatedAt = updatedUser.CreatedAt
            };

            return Ok(userProfile);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "User not found" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("me")]
    public async Task<IActionResult> DeleteAccount()
    {
        var userId = GetCurrentUserId();

        try
        {
            await _userService.DeleteAccountAsync(userId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "User not found" });
        }
    }

    [HttpPost("me/profile-picture")]
    [RequestSizeLimit(5 * 1024 * 1024)] // 5MB limit
    [EnableRateLimiting("upload")]
    public async Task<IActionResult> UploadProfilePicture([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No file uploaded" });
        }

        // Validate file type
        var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif" };
        if (!allowedTypes.Contains(file.ContentType.ToLowerInvariant()))
        {
            return BadRequest(new { message = "Only JPEG, PNG, and GIF images are allowed" });
        }

        var userId = GetCurrentUserId();

        try
        {
            using var stream = file.OpenReadStream();
            var imageUrl = await _imageService.UploadProfilePictureAsync(stream, file.FileName, userId);
            
            var updatedUser = await _userService.UpdateProfilePictureAsync(userId, imageUrl);

            var userProfile = new UserProfile
            {
                Id = updatedUser.Id,
                Email = updatedUser.Email,
                Username = updatedUser.Username,
                ProfilePictureUrl = updatedUser.ProfilePictureUrl,
                Bio = updatedUser.Bio,
                CreatedAt = updatedUser.CreatedAt
            };

            return Ok(userProfile);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "User not found" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to upload profile picture", error = ex.Message });
        }
    }
}
