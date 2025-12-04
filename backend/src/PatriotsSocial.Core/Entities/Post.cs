using Newtonsoft.Json;

namespace PatriotsSocial.Core.Entities;

public class Post : IEntity
{
    [JsonProperty("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string AuthorId { get; set; } = string.Empty;
    public string AuthorUsername { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsEdited { get; set; }
    public int ReplyCount { get; set; }
    public ReactionCounts ReactionCounts { get; set; } = new();
    
    // CosmosDB optimistic concurrency
    public string _etag { get; set; } = string.Empty;
}
