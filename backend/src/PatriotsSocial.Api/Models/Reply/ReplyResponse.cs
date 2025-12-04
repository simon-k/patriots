namespace PatriotsSocial.Api.Models.Reply;

public class ReplyResponse
{
    public required string Id { get; set; }
    public required string PostId { get; set; }
    public required string AuthorId { get; set; }
    public required string AuthorUsername { get; set; }
    public string? AuthorProfilePictureUrl { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsEdited { get; set; }
    public required ReactionCountsDto ReactionCounts { get; set; }
}

public class ReactionCountsDto
{
    public int Like { get; set; }
    public int Love { get; set; }
    public int Celebrate { get; set; }
    public int Insightful { get; set; }
    public int Total { get; set; }
}
