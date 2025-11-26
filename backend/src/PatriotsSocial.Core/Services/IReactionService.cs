using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Core.Services;

/// <summary>
/// Service interface for Reaction business logic
/// </summary>
public interface IReactionService
{
    Task<Reaction> AddReactionAsync(string targetId, TargetType targetType, string userId, ReactionType reactionType, string? postId = null);
    Task RemoveReactionAsync(string targetId, TargetType targetType, string userId, ReactionType reactionType, string? postId = null);
    Task<List<Reaction>> GetReactionsByTargetAsync(string targetId);
    Task<Reaction?> GetUserReactionAsync(string targetId, string userId);
}
