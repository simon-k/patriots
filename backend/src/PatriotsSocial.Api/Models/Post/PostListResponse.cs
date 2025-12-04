namespace PatriotsSocial.Api.Models.Post;

public class PostListResponse
{
    public List<PostResponse> Posts { get; set; } = new();
    public string? ContinuationToken { get; set; }
    public int Count { get; set; }
}
