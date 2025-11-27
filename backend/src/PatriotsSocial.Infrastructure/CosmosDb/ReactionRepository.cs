using Microsoft.Azure.Cosmos;
using PatriotsSocial.Core.Entities;
using PatriotsSocial.Core.Repositories;
using ReactionEntity = PatriotsSocial.Core.Entities.Reaction;

namespace PatriotsSocial.Infrastructure.CosmosDb;

/// <summary>
/// CosmosDB implementation of Reaction repository
/// Partition key: /targetId for efficient querying of reactions by target
/// </summary>
public class ReactionRepository : BaseCosmosRepository<ReactionEntity>, IReactionRepository
{
    public ReactionRepository(CosmosDbConfig config)
        : base(config.GetContainerAsync("Reactions", "/targetId").GetAwaiter().GetResult())
    {
    }

    /// <summary>
    /// Get all reactions for a specific target
    /// </summary>
    public async Task<List<ReactionEntity>> GetByTargetIdAsync(string targetId)
    {
        var queryDefinition = new QueryDefinition(
            "SELECT * FROM c WHERE c.targetId = @targetId")
            .WithParameter("@targetId", targetId);

        var iterator = _container.GetItemQueryIterator<ReactionEntity>(queryDefinition);
        var results = new List<ReactionEntity>();

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            results.AddRange(response);
        }

        return results;
    }

    /// <summary>
    /// Get a user's reaction to a specific target
    /// </summary>
    public async Task<ReactionEntity?> GetByTargetAndUserAsync(string targetId, string userId)
    {
        var queryDefinition = new QueryDefinition(
            "SELECT * FROM c WHERE c.targetId = @targetId AND c.userId = @userId")
            .WithParameter("@targetId", targetId)
            .WithParameter("@userId", userId);

        var iterator = _container.GetItemQueryIterator<ReactionEntity>(queryDefinition);

        if (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            return response.FirstOrDefault();
        }

        return null;
    }

    /// <summary>
    /// Delete a user's reaction to a specific target
    /// </summary>
    public async Task DeleteByTargetAndUserAsync(string targetId, string userId, ReactionType reactionType)
    {
        var reaction = await GetByTargetAndUserAsync(targetId, userId);
        if (reaction != null && reaction.ReactionType == reactionType)
        {
            await DeleteAsync(reaction.Id, targetId);
        }
    }

    /// <summary>
    /// Delete all reactions for a specific target (post or reply)
    /// </summary>
    public async Task DeleteByTargetIdAsync(string targetId)
    {
        var reactions = await GetByTargetIdAsync(targetId);
        foreach (var reaction in reactions)
        {
            await DeleteAsync(reaction.Id, targetId);
        }
    }
}
