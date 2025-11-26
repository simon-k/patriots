using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Core.Services;

/// <summary>
/// Service interface for Reply business logic
/// </summary>
public interface IReplyService
{
    Task<Reply> CreateReplyAsync(string postId, string authorId, string authorUsername, string content);
    Task<Reply?> GetReplyByIdAsync(string replyId, string postId);
    Task<List<Reply>> GetRepliesByPostIdAsync(string postId);
    Task<Reply?> UpdateReplyAsync(string replyId, string postId, string authorId, string content);
    Task<bool> DeleteReplyAsync(string replyId, string postId, string authorId);
}
