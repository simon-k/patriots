using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PatriotsSocial.Api.Models.User;
using PatriotsSocial.Core.Services;

namespace PatriotsSocial.Api.Controllers;

/// <summary>
/// Controller for user profile management operations
/// All endpoints require authentication
/// </summary>
[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IImageService _imageService;

    /// <summary>
    /// Initialize users controller with required services
    /// </summary>
    public UsersController(IUserService userService, IImageService imageService)
    {
        _userService = userService;
        _imageService = imageService;
    }

    /// <summary>
    /// Extract current user ID from JWT token claims
    /// </summary>
    /// <returns>User ID from token</returns>
    /// <exception cref="UnauthorizedAccessException">If user ID not found in token</exception>
    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User ID not found in token");
    }

    /// <summary>
    /// Get current authenticated user's profile
    /// </summary>
    /// <returns>User profile data</returns>
    /// <response code="200">User profile retrieved successfully</response>
    /// <response code="401">Not authenticated</response>
    /// <response code="404">User not found</response>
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

    /// <summary>
    /// Update current user's profile (username and/or bio)
    /// </summary>
    /// <param name="request">Updated username and/or bio (bio max 500 chars)</param>
    /// <returns>Updated user profile</returns>
    /// <response code="200">Profile updated successfully</response>
    /// <response code="400">Validation failed or username already taken</response>
    /// <response code="401">Not authenticated</response>
    /// <response code="404">User not found</response>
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
