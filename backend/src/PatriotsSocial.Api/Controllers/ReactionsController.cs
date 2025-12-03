using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PatriotsSocial.Api.Models.Reaction;
using PatriotsSocial.Core.Entities;
using PatriotsSocial.Core.Services;
using System.Security.Claims;

namespace PatriotsSocial.Api.Controllers;

/// <summary>
/// Controller for managing emoji reactions on posts and replies
/// All endpoints require authentication and are rate-limited
/// Implements toggle logic: adding same reaction removes it
/// </summary>
[ApiController]
[Route("api")]
public class ReactionsController : ControllerBase
{
    private readonly IReactionService _reactionService;

    /// <summary>
    /// Initialize reactions controller with reaction service
    /// </summary>
    public ReactionsController(IReactionService reactionService)
    {
        _reactionService = reactionService;
    }

    /// <summary>
    /// Add emoji reaction to a post (toggle logic: if same reaction exists, it will be removed)
    /// Updates reaction counts on the post entity
    /// </summary>
    /// <param name="postId">ID of the post to react to</param>
    /// <param name="request">Reaction type (like, love, celebrate, insightful)</param>
    /// <returns>Reaction type that was applied</returns>
    /// <response code="200">Reaction added/toggled successfully</response>
    /// <response code="401">Not authenticated</response>
    /// <response code="429">Rate limit exceeded</response>
    [HttpPost("posts/{postId}/reactions")]
    [Authorize]
    [EnableRateLimiting("reaction")]
    public async Task<IActionResult> AddPostReaction(string postId, [FromBody] AddReactionRequest request)
    {
        var userId = GetCurrentUserId();

        var reaction = await _reactionService.AddReactionAsync(
            postId,
            TargetType.Post,
            userId,
            request.ReactionType
        );

        return Ok(new { reactionType = reaction.ReactionType.ToString() });
    }

    /// <summary>
    /// Remove a reaction from a post
    /// </summary>
    [HttpDelete("posts/{postId}/reactions/{reactionType}")]
    [Authorize]
    public async Task<IActionResult> RemovePostReaction(string postId, string reactionType)
    {
        var userId = GetCurrentUserId();

        if (!Enum.TryParse<ReactionType>(reactionType, true, out var parsedReactionType))
        {
            return BadRequest(new { message = "Invalid reaction type" });
        }

        await _reactionService.RemoveReactionAsync(
            postId,
            TargetType.Post,
            userId,
            parsedReactionType
        );

        return NoContent();
    }

    /// <summary>
    /// Add a reaction to a reply (toggle logic)
    /// </summary>
    [HttpPost("posts/{postId}/replies/{replyId}/reactions")]
    [Authorize]
    [EnableRateLimiting("reaction")]
    public async Task<IActionResult> AddReplyReaction(string postId, string replyId, [FromBody] AddReactionRequest request)
    {
        var userId = GetCurrentUserId();

        var reaction = await _reactionService.AddReactionAsync(
            replyId,
            TargetType.Reply,
            userId,
            request.ReactionType,
            postId  // Pass postId for reply partition key
        );

        return Ok(new { reactionType = reaction.ReactionType.ToString() });
    }

    /// <summary>
    /// Remove a reaction from a reply
    /// </summary>
    [HttpDelete("posts/{postId}/replies/{replyId}/reactions/{reactionType}")]
    [Authorize]
    public async Task<IActionResult> RemoveReplyReaction(string postId, string replyId, string reactionType)
    {
        var userId = GetCurrentUserId();

        if (!Enum.TryParse<ReactionType>(reactionType, true, out var parsedReactionType))
        {
            return BadRequest(new { message = "Invalid reaction type" });
        }

        await _reactionService.RemoveReactionAsync(
            replyId,
            TargetType.Reply,
            userId,
            parsedReactionType,
            postId  // Pass postId for reply partition key
        );

        return NoContent();
    }

    private string GetCurrentUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new UnauthorizedAccessException("User ID not found in token");
    }
}
