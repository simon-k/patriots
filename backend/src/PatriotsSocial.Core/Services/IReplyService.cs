using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Core.Services;

/// <summary>
/// Service interface for Reply business logic
/// </summary>
public interface IReplyService
{
    /// <summary>
    /// Create a new reply to a post with HTML sanitization and increment parent post reply count
    /// </summary>
    /// <param name="postId">ID of the post being replied to</param>
    /// <param name="authorId">ID of the user creating the reply</param>
    /// <param name="authorUsername">Username of the reply author</param>
    /// <param name="content">HTML content of the reply (max 2000 chars, will be sanitized)</param>
    /// <returns>Created reply entity</returns>
    Task<Reply> CreateReplyAsync(string postId, string authorId, string authorUsername, string content);
    
    /// <summary>
    /// Get a single reply by ID and post ID
    /// </summary>
    /// <param name="replyId">Unique identifier of the reply</param>
    /// <param name="postId">Post ID (partition key)</param>
    /// <returns>Reply if found, null otherwise</returns>
    Task<Reply?> GetReplyByIdAsync(string replyId, string postId);
    
    /// <summary>
    /// Get all replies for a post, sorted by creation date ascending (oldest first)
    /// </summary>
    /// <param name="postId">ID of the post to get replies for</param>
    /// <returns>List of replies sorted chronologically</returns>
    Task<List<Reply>> GetRepliesByPostIdAsync(string postId);
    
    /// <summary>
    /// Update an existing reply's content (author-only, sets isEdited flag)
    /// </summary>
    /// <param name="replyId">ID of the reply to update</param>
    /// <param name="postId">Post ID (partition key)</param>
    /// <param name="authorId">ID of the author (must match reply author)</param>
    /// <param name="content">Updated HTML content (will be sanitized)</param>
    /// <returns>Updated reply if successful, null if not found or unauthorized</returns>
    Task<Reply?> UpdateReplyAsync(string replyId, string postId, string authorId, string content);
    
    /// <summary>
    /// Delete a reply (author-only, decrements parent post reply count)
    /// </summary>
    /// <param name="replyId">ID of the reply to delete</param>
    /// <param name="postId">Post ID (partition key)</param>
    /// <param name="authorId">ID of the author (must match reply author)</param>
    /// <returns>True if deleted, false if not found or unauthorized</returns>
    Task<bool> DeleteReplyAsync(string replyId, string postId, string authorId);
}
