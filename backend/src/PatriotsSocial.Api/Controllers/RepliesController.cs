using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PatriotsSocial.Api.Models.Reply;
using PatriotsSocial.Core.Services;
using System.Security.Claims;

namespace PatriotsSocial.Api.Controllers;

/// <summary>
/// Controller for managing threaded replies on posts
/// GET endpoints allow anonymous access, write operations require authentication
/// </summary>
[ApiController]
[Route("api/posts/{postId}/replies")]
public class RepliesController : ControllerBase
{
    private readonly IReplyService _replyService;
    private readonly IUserService _userService;

    /// <summary>
    /// Initialize replies controller with required services
    /// </summary>
    public RepliesController(IReplyService replyService, IUserService userService)
    {
        _replyService = replyService;
        _userService = userService;
    }

    /// <summary>
    /// Get all replies for a specific post, sorted chronologically (oldest first)
    /// </summary>
    /// <param name="postId">ID of the post to get replies for</param>
    /// <returns>List of replies with author information</returns>
    /// <response code="200">Replies retrieved successfully</response>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetRepliesByPostId(string postId)
    {
        var replies = await _replyService.GetRepliesByPostIdAsync(postId);

        var response = new List<ReplyResponse>();
        foreach (var r in replies)
        {
            var author = await _userService.GetByIdAsync(r.AuthorId);
            response.Add(new ReplyResponse
            {
                Id = r.Id,
                PostId = r.PostId,
                AuthorId = r.AuthorId,
                AuthorUsername = r.AuthorUsername,
                AuthorProfilePictureUrl = author?.ProfilePictureUrl,
                Content = r.Content,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt,
                IsEdited = r.IsEdited,
                ReactionCounts = new ReactionCountsDto
                {
                    Like = r.ReactionCounts.Like,
                    Love = r.ReactionCounts.Love,
                    Celebrate = r.ReactionCounts.Celebrate,
                    Insightful = r.ReactionCounts.Insightful,
                    Total = r.ReactionCounts.Total
                }
            });
        }

        return Ok(response);
    }

    /// <summary>
    /// Create a new reply (authenticated users only)
    /// </summary>
    [HttpPost]
    [Authorize]
    [EnableRateLimiting("reply-create")]
    public async Task<IActionResult> CreateReply(string postId, [FromBody] CreateReplyRequest request)
    {
        var userId = GetCurrentUserId();
        var username = GetCurrentUsername();

        var reply = await _replyService.CreateReplyAsync(postId, userId, username, request.Content);
        var author = await _userService.GetByIdAsync(userId);

        var response = new ReplyResponse
        {
            Id = reply.Id,
            PostId = reply.PostId,
            AuthorId = reply.AuthorId,
            AuthorUsername = reply.AuthorUsername,
            AuthorProfilePictureUrl = author?.ProfilePictureUrl,
            Content = reply.Content,
            CreatedAt = reply.CreatedAt,
            UpdatedAt = reply.UpdatedAt,
            IsEdited = reply.IsEdited,
            ReactionCounts = new ReactionCountsDto
            {
                Like = reply.ReactionCounts.Like,
                Love = reply.ReactionCounts.Love,
                Celebrate = reply.ReactionCounts.Celebrate,
                Insightful = reply.ReactionCounts.Insightful,
                Total = reply.ReactionCounts.Total
            }
        };

        return CreatedAtAction(nameof(GetRepliesByPostId), new { postId = reply.PostId }, response);
    }

    /// <summary>
    /// Update a reply (author only)
    /// </summary>
    [HttpPatch("{replyId}")]
    [Authorize]
    public async Task<IActionResult> UpdateReply(string postId, string replyId, [FromBody] EditReplyRequest request)
    {
        var userId = GetCurrentUserId();

        try
        {
            var reply = await _replyService.UpdateReplyAsync(replyId, postId, userId, request.Content);

            if (reply == null)
            {
                return NotFound(new { message = "Reply not found" });
            }

            var author = await _userService.GetByIdAsync(userId);
            var response = new ReplyResponse
            {
                Id = reply.Id,
                PostId = reply.PostId,
                AuthorId = reply.AuthorId,
                AuthorUsername = reply.AuthorUsername,
                AuthorProfilePictureUrl = author?.ProfilePictureUrl,
                Content = reply.Content,
                CreatedAt = reply.CreatedAt,
                UpdatedAt = reply.UpdatedAt,
                IsEdited = reply.IsEdited,
                ReactionCounts = new ReactionCountsDto
                {
                    Like = reply.ReactionCounts.Like,
                    Love = reply.ReactionCounts.Love,
                    Celebrate = reply.ReactionCounts.Celebrate,
                    Insightful = reply.ReactionCounts.Insightful,
                    Total = reply.ReactionCounts.Total
                }
            };

            return Ok(response);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    /// <summary>
    /// Delete a reply (author only)
    /// </summary>
    [HttpDelete("{replyId}")]
    [Authorize]
    public async Task<IActionResult> DeleteReply(string postId, string replyId)
    {
        var userId = GetCurrentUserId();

        try
        {
            var deleted = await _replyService.DeleteReplyAsync(replyId, postId, userId);

            if (!deleted)
            {
                return NotFound(new { message = "Reply not found" });
            }

            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    private string GetCurrentUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new UnauthorizedAccessException("User ID not found in token");
    }

    private string GetCurrentUsername()
    {
        return User.FindFirst(ClaimTypes.Name)?.Value
            ?? throw new UnauthorizedAccessException("Username not found in token");
    }
}
