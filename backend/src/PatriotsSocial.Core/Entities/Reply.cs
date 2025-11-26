using System.Text.Json.Serialization;

namespace PatriotsSocial.Core.Entities;

/// <summary>
/// Represents a reply to a post
/// </summary>
public class Reply : IEntity
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("postId")]
    public required string PostId { get; set; }

    [JsonPropertyName("authorId")]
    public required string AuthorId { get; set; }

    [JsonPropertyName("authorUsername")]
    public required string AuthorUsername { get; set; }

    [JsonPropertyName("content")]
    public required string Content { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [JsonPropertyName("updatedAt")]
    public DateTime? UpdatedAt { get; set; }

    [JsonPropertyName("isEdited")]
    public bool IsEdited { get; set; } = false;

    [JsonPropertyName("reactionCounts")]
    public ReactionCounts ReactionCounts { get; set; } = new();

    [JsonPropertyName("_etag")]
    public string? _etag { get; set; }
}
