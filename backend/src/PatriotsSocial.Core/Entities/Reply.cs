using Newtonsoft.Json;

namespace PatriotsSocial.Core.Entities;

/// <summary>
/// Represents a reply to a post
/// </summary>
public class Reply : IEntity
{
    [JsonProperty("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonProperty("postId")]
    public required string PostId { get; set; }

    [JsonProperty("authorId")]
    public required string AuthorId { get; set; }

    [JsonProperty("authorUsername")]
    public required string AuthorUsername { get; set; }

    [JsonProperty("content")]
    public required string Content { get; set; }

    [JsonProperty("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [JsonProperty("updatedAt")]
    public DateTime? UpdatedAt { get; set; }

    [JsonProperty("isEdited")]
    public bool IsEdited { get; set; } = false;

    [JsonProperty("reactionCounts")]
    public ReactionCounts ReactionCounts { get; set; } = new();

    [JsonProperty("_etag")]
    public string? _etag { get; set; }
}
