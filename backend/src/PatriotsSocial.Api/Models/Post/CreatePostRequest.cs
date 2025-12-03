namespace PatriotsSocial.Api.Models.Post;

/// <summary>
/// Request model for creating a new post
/// </summary>
public class CreatePostRequest
{
    /// <summary>
    /// Post title
    /// </summary>
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Post content in HTML format (max 5000 characters, will be sanitized)
    /// Supports WYSIWYG formatting: bold, italic, underline, lists, links, alignment
    /// </summary>
    public string Content { get; set; } = string.Empty;
}
