using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatriotsSocial.Api.Models.Post;
using PatriotsSocial.Core.Services;

namespace PatriotsSocial.Api.Controllers;

[ApiController]
[Route("api/posts")]
public class PostsController : ControllerBase
{
    private readonly IPostService _postService;

    public PostsController(IPostService postService)
    {
        _postService = postService;
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User ID not found in token");
    }

    private string GetCurrentUsername()
    {
        return User.FindFirstValue(ClaimTypes.Name)
            ?? throw new UnauthorizedAccessException("Username not found in token");
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllPosts([FromQuery] int limit = 20, [FromQuery] string? continuationToken = null)
    {
        if (limit < 1 || limit > 100)
        {
            return BadRequest(new { message = "Limit must be between 1 and 100" });
        }

        var (posts, nextToken) = await _postService.GetAllPostsAsync(limit, continuationToken);

        var response = new PostListResponse
        {
            Posts = posts.Select(p => new PostResponse
            {
                Id = p.Id,
                AuthorId = p.AuthorId,
                AuthorUsername = p.AuthorUsername,
                Title = p.Title,
                Content = p.Content,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                IsEdited = p.IsEdited,
                ReplyCount = p.ReplyCount,
                ReactionCounts = new ReactionCountsDto
                {
                    Like = p.ReactionCounts.Like,
                    Love = p.ReactionCounts.Love,
                    Celebrate = p.ReactionCounts.Celebrate,
                    Insightful = p.ReactionCounts.Insightful,
                    Total = p.ReactionCounts.Total
                }
            }).ToList(),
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

        var response = new PostResponse
        {
            Id = post.Id,
            AuthorId = post.AuthorId,
            AuthorUsername = post.AuthorUsername,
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

        return Ok(response);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreatePost([FromBody] CreatePostRequest request)
    {
        var userId = GetCurrentUserId();
        var username = GetCurrentUsername();

        var post = await _postService.CreatePostAsync(userId, username, request.Title, request.Content);

        var response = new PostResponse
        {
            Id = post.Id,
            AuthorId = post.AuthorId,
            AuthorUsername = post.AuthorUsername,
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

            var response = new PostResponse
            {
                Id = post.Id,
                AuthorId = post.AuthorId,
                AuthorUsername = post.AuthorUsername,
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
}
