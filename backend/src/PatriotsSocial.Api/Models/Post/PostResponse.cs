namespace PatriotsSocial.Api.Models.Post;

public class PostResponse
{
    public string Id { get; set; } = string.Empty;
    public string AuthorId { get; set; } = string.Empty;
    public string AuthorUsername { get; set; } = string.Empty;
    public string? AuthorProfilePictureUrl { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsEdited { get; set; }
    public int ReplyCount { get; set; }
    public ReactionCountsDto ReactionCounts { get; set; } = new();
}

public class ReactionCountsDto
{
    public int Like { get; set; }
    public int Love { get; set; }
    public int Celebrate { get; set; }
    public int Insightful { get; set; }
    public int Total { get; set; }
}
