using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PatriotsSocial.Api.Models.Post;
using PatriotsSocial.Core.Services;

namespace PatriotsSocial.Api.Controllers;

/// <summary>
/// Controller for post management: create, read, update, delete posts
/// GET endpoints allow anonymous access, write operations require authentication
/// </summary>
[ApiController]
[Route("api/posts")]
public class PostsController : ControllerBase
{
    private readonly IPostService _postService;
    private readonly IUserService _userService;

    /// <summary>
    /// Initialize posts controller with required services
    /// </summary>
    public PostsController(IPostService postService, IUserService userService)
    {
        _postService = postService;
        _userService = userService;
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
    /// Extract current username from JWT token claims
    /// </summary>
    /// <returns>Username from token</returns>
    /// <exception cref="UnauthorizedAccessException">If username not found in token</exception>
    private string GetCurrentUsername()
    {
        return User.FindFirstValue(ClaimTypes.Name)
            ?? throw new UnauthorizedAccessException("Username not found in token");
    }

    /// <summary>
    /// Get all posts with pagination support
    /// </summary>
    /// <param name="limit">Number of posts to return (1-100, default: 20)</param>
    /// <param name="continuationToken">Token for fetching next page of results</param>
    /// <returns>Paginated list of posts with continuation token</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllPosts([FromQuery] int limit = 20, [FromQuery] string? continuationToken = null)
    {
        // Validate limit parameter
        if (limit < 1 || limit > 100)
        {
            return BadRequest(new { message = "Limit must be between 1 and 100" });
        }

        var (posts, nextToken) = await _postService.GetAllPostsAsync(limit, continuationToken);

        var postResponses = new List<PostResponse>();
        foreach (var post in posts)
        {
            postResponses.Add(await MapToPostResponse(post));
        }

        var response = new PostListResponse
        {
            Posts = postResponses,
            ContinuationToken = nextToken,
            Count = posts.Count
        };

        return Ok(response);
    }

    [HttpGet("{postId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPost(string postId)
    {
        var post = await _postService.GetPostByIdAsync(postId);

        if (post == null)
        {
            return NotFound(new { message = "Post not found" });
        }

        var response = await MapToPostResponse(post);

        return Ok(response);
    }

    [HttpPost]
    [Authorize]
    [EnableRateLimiting("post-create")]
    public async Task<IActionResult> CreatePost([FromBody] CreatePostRequest request)
    {
        var userId = GetCurrentUserId();
        var username = GetCurrentUsername();

        var post = await _postService.CreatePostAsync(userId, username, request.Title, request.Content);

        var response = await MapToPostResponse(post);

        return CreatedAtAction(nameof(GetPost), new { postId = post.Id }, response);
    }

    [HttpPatch("{postId}")]
    [Authorize]
    public async Task<IActionResult> UpdatePost(string postId, [FromBody] EditPostRequest request)
    {
        var userId = GetCurrentUserId();

        try
        {
            var post = await _postService.UpdatePostAsync(postId, userId, request.Title, request.Content);

            var response = await MapToPostResponse(post);

            return Ok(response);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Post not found" });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
    }

    [HttpDelete("{postId}")]
    [Authorize]
    public async Task<IActionResult> DeletePost(string postId)
    {
        var userId = GetCurrentUserId();

        try
        {
            await _postService.DeletePostAsync(postId, userId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Post not found" });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
    }

    private async Task<PostResponse> MapToPostResponse(PatriotsSocial.Core.Entities.Post post)
    {
        var author = await _userService.GetByIdAsync(post.AuthorId);
        
        return new PostResponse
        {
            Id = post.Id,
            AuthorId = post.AuthorId,
            AuthorUsername = post.AuthorUsername,
            AuthorProfilePictureUrl = author?.ProfilePictureUrl,
            Title = post.Title,
            Content = post.Content,
            CreatedAt = post.CreatedAt,
            UpdatedAt = post.UpdatedAt,
            IsEdited = post.IsEdited,
            ReplyCount = post.ReplyCount,
            ReactionCounts = new ReactionCountsDto
            {
                Like = post.ReactionCounts.Like,
                Love = post.ReactionCounts.Love,
                Celebrate = post.ReactionCounts.Celebrate,
                Insightful = post.ReactionCounts.Insightful,
                Total = post.ReactionCounts.Total
            }
        };
    }
}
