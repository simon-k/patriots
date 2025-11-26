using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Core.Repositories;

public interface IPostRepository : IRepository<Post>
{
    Task<(List<Post> Posts, string? ContinuationToken)> GetAllAsync(int limit = 20, string? continuationToken = null);
    Task<List<Post>> GetByAuthorIdAsync(string authorId);
    Task IncrementReplyCountAsync(string postId);
}
