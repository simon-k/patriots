using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Linq;
using PatriotsSocial.Core.Repositories;
using ReplyEntity = PatriotsSocial.Core.Entities.Reply;

namespace PatriotsSocial.Infrastructure.CosmosDb;

/// <summary>
/// CosmosDB implementation of Reply repository
/// Partition key: /postId for efficient querying of replies by post
/// </summary>
public class ReplyRepository : BaseCosmosRepository<ReplyEntity>, IReplyRepository
{
    public ReplyRepository(CosmosDbConfig config)
        : base(config.GetContainerAsync("Replies", "/postId").GetAwaiter().GetResult())
    {
    }

    /// <summary>
    /// Get all replies for a specific post, sorted by creation date ascending (oldest first)
    /// </summary>
    public async Task<List<ReplyEntity>> GetByPostIdAsync(string postId)
    {
        var queryDefinition = new QueryDefinition(
            "SELECT * FROM c WHERE c.postId = @postId ORDER BY c.createdAt ASC")
            .WithParameter("@postId", postId);

        var iterator = _container.GetItemQueryIterator<ReplyEntity>(queryDefinition);
        var results = new List<ReplyEntity>();

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            results.AddRange(response);
        }

        return results;
    }
}
