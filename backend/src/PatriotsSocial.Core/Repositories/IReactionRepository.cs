using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Core.Repositories;

/// <summary>
/// Repository interface for Reaction operations
/// </summary>
public interface IReactionRepository : IRepository<Reaction>
{
    /// <summary>
    /// Get all reactions for a specific target
    /// </summary>
    Task<List<Reaction>> GetByTargetIdAsync(string targetId);

    /// <summary>
    /// Get a user's reaction to a specific target
    /// </summary>
    Task<Reaction?> GetByTargetAndUserAsync(string targetId, string userId);

    /// <summary>
    /// Delete a user's reaction to a specific target
    /// </summary>
    Task DeleteByTargetAndUserAsync(string targetId, string userId, ReactionType reactionType);

    /// <summary>
    /// Delete all reactions for a specific target (post or reply)
    /// </summary>
    Task DeleteByTargetIdAsync(string targetId);
}
