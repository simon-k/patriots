using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Core.Repositories;

/// <summary>
/// Repository interface for Reply operations
/// </summary>
public interface IReplyRepository : IRepository<Reply>
{
    /// <summary>
    /// Get all replies for a specific post, sorted by creation date ascending
    /// </summary>
    Task<List<Reply>> GetByPostIdAsync(string postId);
}
