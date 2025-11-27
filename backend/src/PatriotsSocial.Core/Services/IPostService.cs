using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Core.Services;

public interface IPostService
{
    Task<Post> CreatePostAsync(string authorId, string authorUsername, string title, string content);
    Task<Post?> GetPostByIdAsync(string postId);
    Task<(List<Post> Posts, string? ContinuationToken)> GetAllPostsAsync(int limit = 20, string? continuationToken = null);
    Task<List<Post>> GetPostsByAuthorAsync(string authorId);
    Task<Post> UpdatePostAsync(string postId, string authorId, string title, string content);
    Task DeletePostAsync(string postId, string authorId);
}
