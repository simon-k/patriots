using System.Text.Json.Serialization;

namespace PatriotsSocial.Core.Entities;

/// <summary>
/// Represents a user's reaction to a post or reply
/// </summary>
public class Reaction : IEntity
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("targetId")]
    public required string TargetId { get; set; }

    [JsonPropertyName("targetType")]
    public required TargetType TargetType { get; set; }

    [JsonPropertyName("userId")]
    public required string UserId { get; set; }

    [JsonPropertyName("reactionType")]
    public required ReactionType ReactionType { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// For Reply reactions, stores the postId (partition key for reply lookup)
    /// For Post reactions, this is null
    /// </summary>
    [JsonPropertyName("postId")]
    public string? PostId { get; set; }

    [JsonPropertyName("_etag")]
    public string? _etag { get; set; }
}
