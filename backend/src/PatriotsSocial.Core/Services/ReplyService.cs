using Ganss.Xss;
using PatriotsSocial.Core.Entities;
using PatriotsSocial.Core.Repositories;

namespace PatriotsSocial.Core.Services;

/// <summary>
/// Service for Reply business logic with HTML sanitization
/// </summary>
public class ReplyService : IReplyService
{
    private readonly IReplyRepository _replyRepository;
    private readonly IPostRepository _postRepository;
    private readonly IReactionRepository _reactionRepository;
    private readonly HtmlSanitizer _htmlSanitizer;

    public ReplyService(IReplyRepository replyRepository, IPostRepository postRepository, IReactionRepository reactionRepository)
    {
        _replyRepository = replyRepository;
        _postRepository = postRepository;
        _reactionRepository = reactionRepository;

        // Configure HTML sanitizer to allow safe formatting tags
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

        _htmlSanitizer.AllowedAttributes.Clear();
        _htmlSanitizer.AllowedAttributes.Add("href");
        _htmlSanitizer.AllowedAttributes.Add("target");
        _htmlSanitizer.AllowedAttributes.Add("rel");

        _htmlSanitizer.AllowedSchemes.Clear();
        _htmlSanitizer.AllowedSchemes.Add("http");
        _htmlSanitizer.AllowedSchemes.Add("https");
    }

    public async Task<Reply> CreateReplyAsync(string postId, string authorId, string authorUsername, string content)
    {
        // Verify the parent post exists
        var post = await _postRepository.GetByIdAsync(postId, postId);
        if (post == null)
        {
            throw new InvalidOperationException($"Post with ID {postId} not found");
        }

        var sanitizedContent = _htmlSanitizer.Sanitize(content);

        var reply = new Reply
        {
            PostId = postId,
            AuthorId = authorId,
            AuthorUsername = authorUsername,
            Content = sanitizedContent,
            CreatedAt = DateTime.UtcNow
        };

        var createdReply = await _replyRepository.CreateAsync(reply, postId);

        // Increment the reply count on the parent post
        await _postRepository.IncrementReplyCountAsync(postId);

        return createdReply;
    }

    public async Task<Reply?> GetReplyByIdAsync(string replyId, string postId)
    {
        return await _replyRepository.GetByIdAsync(replyId, postId);
    }

    public async Task<List<Reply>> GetRepliesByPostIdAsync(string postId)
    {
        return await _replyRepository.GetByPostIdAsync(postId);
    }

    public async Task<Reply?> UpdateReplyAsync(string replyId, string postId, string authorId, string content)
    {
        var reply = await _replyRepository.GetByIdAsync(replyId, postId);
        if (reply == null)
        {
            return null;
        }

        // Verify the user is the author
        if (reply.AuthorId != authorId)
        {
            throw new UnauthorizedAccessException("Only the author can edit this reply");
        }

        var sanitizedContent = _htmlSanitizer.Sanitize(content);

        reply.Content = sanitizedContent;
        reply.UpdatedAt = DateTime.UtcNow;
        reply.IsEdited = true;

        return await _replyRepository.UpdateAsync(reply, postId);
    }

    public async Task<bool> DeleteReplyAsync(string replyId, string postId, string authorId)
    {
        var reply = await _replyRepository.GetByIdAsync(replyId, postId);
        if (reply == null)
        {
            return false;
        }

        // Verify the user is the author
        if (reply.AuthorId != authorId)
        {
            throw new UnauthorizedAccessException("Only the author can delete this reply");
        }

        // Delete all reactions for this reply
        await _reactionRepository.DeleteByTargetIdAsync(replyId);

        // Delete the reply
        await _replyRepository.DeleteAsync(replyId, postId);

        // Note: We don't decrement the reply count as per common social media behavior
        // (keeps the count even if replies are deleted)

        return true;
    }
}
