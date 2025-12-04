using PatriotsSocial.Core.Entities;
using PatriotsSocial.Core.Repositories;

namespace PatriotsSocial.Core.Services;

/// <summary>
/// Service for Reaction business logic with automatic reaction count updates
/// </summary>
public class ReactionService : IReactionService
{
    private readonly IReactionRepository _reactionRepository;
    private readonly IPostRepository _postRepository;
    private readonly IReplyRepository _replyRepository;

    public ReactionService(
        IReactionRepository reactionRepository,
        IPostRepository postRepository,
        IReplyRepository replyRepository)
    {
        _reactionRepository = reactionRepository;
        _postRepository = postRepository;
        _replyRepository = replyRepository;
    }

    public async Task<Reaction> AddReactionAsync(string targetId, TargetType targetType, string userId, ReactionType reactionType, string? postId = null)
    {
        // Check if user already reacted to this target
        var existingReaction = await _reactionRepository.GetByTargetAndUserAsync(targetId, userId);
        
        if (existingReaction != null)
        {
            // If same reaction type, this is a no-op (toggle off should use RemoveReactionAsync)
            if (existingReaction.ReactionType == reactionType)
            {
                return existingReaction;
            }

            // Different reaction type - remove old one first
            await RemoveReactionAsync(targetId, targetType, userId, existingReaction.ReactionType, postId);
        }

        // Create new reaction
        var reaction = new Reaction
        {
            TargetId = targetId,
            TargetType = targetType,
            UserId = userId,
            ReactionType = reactionType,
            CreatedAt = DateTime.UtcNow,
            PostId = postId
        };

        var createdReaction = await _reactionRepository.CreateAsync(reaction, targetId);

        // Update reaction counts on the target (eventual consistency)
        await UpdateReactionCountsAsync(targetId, targetType, postId);

        return createdReaction;
    }

    public async Task RemoveReactionAsync(string targetId, TargetType targetType, string userId, ReactionType reactionType, string? postId = null)
    {
        await _reactionRepository.DeleteByTargetAndUserAsync(targetId, userId, reactionType);

        // Update reaction counts on the target (eventual consistency)
        await UpdateReactionCountsAsync(targetId, targetType, postId);
    }

    public async Task<List<Reaction>> GetReactionsByTargetAsync(string targetId)
    {
        return await _reactionRepository.GetByTargetIdAsync(targetId);
    }

    public async Task<Reaction?> GetUserReactionAsync(string targetId, string userId)
    {
        return await _reactionRepository.GetByTargetAndUserAsync(targetId, userId);
    }

    /// <summary>
    /// Update reaction counts on the target entity
    /// </summary>
    private async Task UpdateReactionCountsAsync(string targetId, TargetType targetType, string? postId)
    {
        var reactions = await _reactionRepository.GetByTargetIdAsync(targetId);

        var counts = new ReactionCounts
        {
            Like = reactions.Count(r => r.ReactionType == ReactionType.Like),
            Love = reactions.Count(r => r.ReactionType == ReactionType.Love),
            Celebrate = reactions.Count(r => r.ReactionType == ReactionType.Celebrate),
            Insightful = reactions.Count(r => r.ReactionType == ReactionType.Insightful)
        };

        if (targetType == TargetType.Post)
        {
            var post = await _postRepository.GetByIdAsync(targetId, targetId);
            if (post != null)
            {
                post.ReactionCounts = counts;
                await _postRepository.UpdateAsync(post, targetId);
            }
        }
        else if (targetType == TargetType.Reply && postId != null)
        {
            var reply = await _replyRepository.GetByIdAsync(targetId, postId);
            if (reply != null)
            {
                reply.ReactionCounts = counts;
                await _replyRepository.UpdateAsync(reply, postId);
            }
        }
    }
}
