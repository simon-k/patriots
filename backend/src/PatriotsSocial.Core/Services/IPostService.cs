using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Core.Services;

/// <summary>
/// Service for managing posts
/// </summary>
public interface IPostService
{
    /// <summary>
    /// Create a new post
    /// </summary>
    Task<Post> CreatePostAsync(string authorId, string authorUsername, string title, string content);
    
    /// <summary>
    /// Get a single post by ID
    /// </summary>
    Task<Post?> GetPostByIdAsync(string postId);
    
    /// <summary>
    /// Get all posts with pagination support
    /// </summary>
    /// <param name="limit">Maximum number of posts to return (default: 20, max: 100)</param>
    /// <param name="continuationToken">Continuation token from previous request for next page</param>
    /// <returns>Tuple containing list of posts and continuation token for next page</returns>
    Task<(List<Post> Posts, string? ContinuationToken)> GetAllPostsAsync(int limit = 20, string? continuationToken = null);
    
    /// <summary>
    /// Get all posts by a specific author
    /// </summary>
    Task<List<Post>> GetPostsByAuthorAsync(string authorId);
    
    /// <summary>
    /// Update an existing post
    /// </summary>
    Task<Post> UpdatePostAsync(string postId, string authorId, string title, string content);
    
    /// <summary>
    /// Delete a post
    /// </summary>
    Task DeletePostAsync(string postId, string authorId);
}
