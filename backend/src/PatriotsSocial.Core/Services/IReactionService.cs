using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Core.Services;

/// <summary>
/// Service interface for Reaction business logic
/// </summary>
public interface IReactionService
{
    /// <summary>
    /// Add a reaction to a post or reply, updates reaction counts on target entity
    /// Implements toggle logic: if same reaction exists, it will be removed instead
    /// </summary>
    /// <param name="targetId">ID of the post or reply being reacted to</param>
    /// <param name="targetType">Type of target (Post or Reply)</param>
    /// <param name="userId">ID of the user adding the reaction</param>
    /// <param name="reactionType">Type of emoji reaction (Like, Love, Celebrate, Insightful)</param>
    /// <param name="postId">Optional post ID if target is a reply (for partition key)</param>
    /// <returns>Created reaction entity</returns>
    Task<Reaction> AddReactionAsync(string targetId, TargetType targetType, string userId, ReactionType reactionType, string? postId = null);
    
    /// <summary>
    /// Remove a reaction from a post or reply, updates reaction counts on target entity
    /// </summary>
    /// <param name="targetId">ID of the post or reply to remove reaction from</param>
    /// <param name="targetType">Type of target (Post or Reply)</param>
    /// <param name="userId">ID of the user removing the reaction</param>
    /// <param name="reactionType">Type of emoji reaction to remove</param>
    /// <param name="postId">Optional post ID if target is a reply (for partition key)</param>
    Task RemoveReactionAsync(string targetId, TargetType targetType, string userId, ReactionType reactionType, string? postId = null);
    
    /// <summary>
    /// Get all reactions for a specific post or reply
    /// </summary>
    /// <param name="targetId">ID of the post or reply</param>
    /// <returns>List of all reactions on the target</returns>
    Task<List<Reaction>> GetReactionsByTargetAsync(string targetId);
    
    /// <summary>
    /// Get a specific user's reaction on a target (to check if user already reacted)
    /// </summary>
    /// <param name="targetId">ID of the post or reply</param>
    /// <param name="userId">ID of the user to check</param>
    /// <returns>User's reaction if exists, null otherwise</returns>
    Task<Reaction?> GetUserReactionAsync(string targetId, string userId);
}
