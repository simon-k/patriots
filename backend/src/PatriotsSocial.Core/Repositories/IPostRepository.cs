using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Core.Repositories;

/// <summary>
/// Repository for Post entities
/// </summary>
public interface IPostRepository : IRepository<Post>
{
    /// <summary>
    /// Get all posts with cursor-based pagination
    /// </summary>
    /// <param name="limit">Maximum number of posts to return per page (default: 20, max: 100)</param>
    /// <param name="continuationToken">Continuation token from previous request for fetching next page</param>
    /// <returns>Tuple containing list of posts ordered by createdAt descending and continuation token for next page (null if no more results)</returns>
    Task<(List<Post> Posts, string? ContinuationToken)> GetAllAsync(int limit = 20, string? continuationToken = null);
    
    /// <summary>
    /// Get all posts by a specific author
    /// </summary>
    Task<List<Post>> GetByAuthorIdAsync(string authorId);
    
    /// <summary>
    /// Increment the reply count for a post
    /// </summary>
    Task IncrementReplyCountAsync(string postId);
}
