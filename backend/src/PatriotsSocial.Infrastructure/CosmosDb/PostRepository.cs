using Microsoft.Azure.Cosmos;
using PatriotsSocial.Core.Repositories;
using PatriotsSocial.Infrastructure.CosmosDb;
using PostEntity = PatriotsSocial.Core.Entities.Post;

namespace PatriotsSocial.Infrastructure.CosmosDb;

public class PostRepository : BaseCosmosRepository<PostEntity>, IPostRepository
{
    public PostRepository(CosmosDbConfig config)
        : base(config.GetContainerAsync("Posts", "/id").GetAwaiter().GetResult())
    {
    }

    public async Task<(List<PostEntity> Posts, string? ContinuationToken)> GetAllAsync(int limit = 20, string? continuationToken = null)
    {
        var queryDefinition = new QueryDefinition(
            "SELECT * FROM c ORDER BY c.createdAt DESC");

        var requestOptions = new QueryRequestOptions
        {
            MaxItemCount = limit
        };

        var iterator = _container.GetItemQueryIterator<PostEntity>(
            queryDefinition,
            continuationToken,
            requestOptions);

        if (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            return (response.ToList(), response.ContinuationToken);
        }

        return (new List<PostEntity>(), null);
    }

    public async Task<List<PostEntity>> GetByAuthorIdAsync(string authorId)
    {
        var queryDefinition = new QueryDefinition(
            "SELECT * FROM c WHERE c.authorId = @authorId ORDER BY c.createdAt DESC")
            .WithParameter("@authorId", authorId);

        var iterator = _container.GetItemQueryIterator<PostEntity>(queryDefinition);
        var results = new List<PostEntity>();

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            results.AddRange(response);
        }

        return results;
    }

    public async Task IncrementReplyCountAsync(string postId)
    {
        var post = await GetByIdAsync(postId, postId);
        if (post == null)
        {
            throw new KeyNotFoundException($"Post with ID {postId} not found");
        }

        post.ReplyCount++;
        post.UpdatedAt = DateTime.UtcNow;
        await UpdateAsync(post, postId);
    }
}
