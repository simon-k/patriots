using Ganss.Xss;
using PatriotsSocial.Core.Entities;
using PatriotsSocial.Core.Repositories;

namespace PatriotsSocial.Core.Services;

public class PostService : IPostService
{
    private readonly IPostRepository _postRepository;
    private readonly IReplyRepository _replyRepository;
    private readonly IReactionRepository _reactionRepository;
    private readonly HtmlSanitizer _htmlSanitizer;

    public PostService(IPostRepository postRepository, IReplyRepository replyRepository, IReactionRepository reactionRepository)
    {
        _postRepository = postRepository;
        _replyRepository = replyRepository;
        _reactionRepository = reactionRepository;
        
        // Configure HTML Sanitizer to allow basic formatting from WYSIWYG editor
        _htmlSanitizer = new HtmlSanitizer();
        _htmlSanitizer.AllowedTags.Clear();
        _htmlSanitizer.AllowedTags.Add("p");
        _htmlSanitizer.AllowedTags.Add("br");
        _htmlSanitizer.AllowedTags.Add("strong");
        _htmlSanitizer.AllowedTags.Add("b");
        _htmlSanitizer.AllowedTags.Add("em");
        _htmlSanitizer.AllowedTags.Add("i");
        _htmlSanitizer.AllowedTags.Add("u");
        _htmlSanitizer.AllowedTags.Add("ul");
        _htmlSanitizer.AllowedTags.Add("ol");
        _htmlSanitizer.AllowedTags.Add("li");
        _htmlSanitizer.AllowedTags.Add("a");
        _htmlSanitizer.AllowedAttributes.Add("href");
        _htmlSanitizer.AllowedAttributes.Add("target");
        _htmlSanitizer.AllowedAttributes.Add("rel");
        _htmlSanitizer.AllowedSchemes.Add("http");
        _htmlSanitizer.AllowedSchemes.Add("https");
    }

    public async Task<Post> CreatePostAsync(string authorId, string authorUsername, string title, string content)
    {
        Console.WriteLine($"[PostService] CreatePostAsync called by authorId: {authorId}, authorUsername: {authorUsername}");
        var sanitizedContent = _htmlSanitizer.Sanitize(content);
        
        var post = new Post
        {
            AuthorId = authorId,
            AuthorUsername = authorUsername,
            Title = title,
            Content = sanitizedContent,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _postRepository.CreateAsync(post, post.Id);
        return post;
    }

    public async Task<Post?> GetPostByIdAsync(string postId)
    {
        return await _postRepository.GetByIdAsync(postId, postId);
    }

    public async Task<(List<Post> Posts, string? ContinuationToken)> GetAllPostsAsync(int limit = 20, string? continuationToken = null)
    {
        return await _postRepository.GetAllAsync(limit, continuationToken);
    }

    public async Task<List<Post>> GetPostsByAuthorAsync(string authorId)
    {
        return await _postRepository.GetByAuthorIdAsync(authorId);
    }

    public async Task<Post> UpdatePostAsync(string postId, string authorId, string title, string content)
    {
        var post = await _postRepository.GetByIdAsync(postId, postId);
        
        if (post == null)
        {
            throw new KeyNotFoundException($"Post with ID {postId} not found");
        }

        if (post.AuthorId != authorId)
        {
            throw new UnauthorizedAccessException("You can only edit your own posts");
        }

        var sanitizedContent = _htmlSanitizer.Sanitize(content);
        post.Title = title;
        post.Content = sanitizedContent;
        post.UpdatedAt = DateTime.UtcNow;
        post.IsEdited = true;

        await _postRepository.UpdateAsync(post, postId);
        return post;
    }

    public async Task DeletePostAsync(string postId, string authorId)
    {
        var post = await _postRepository.GetByIdAsync(postId, postId);
        
        if (post == null)
        {
            throw new KeyNotFoundException($"Post with ID {postId} not found");
        }

        if (post.AuthorId != authorId)
        {
            throw new UnauthorizedAccessException("You can only delete your own posts");
        }

        // Delete all replies and their reactions associated with this post
        var replies = await _replyRepository.GetByPostIdAsync(postId);
        foreach (var reply in replies)
        {
            // Delete reactions for the reply
            await _reactionRepository.DeleteByTargetIdAsync(reply.Id);
            // Delete the reply
            await _replyRepository.DeleteAsync(reply.Id, postId);
        }

        // Delete all reactions for the post
        await _reactionRepository.DeleteByTargetIdAsync(postId);

        // Delete the post
        await _postRepository.DeleteAsync(postId, postId);
    }
}
