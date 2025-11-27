using Newtonsoft.Json;

namespace PatriotsSocial.Core.Entities;

/// <summary>
/// Represents a user's reaction to a post or reply
/// </summary>
public class Reaction : IEntity
{
    [JsonProperty("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonProperty("targetId")]
    public required string TargetId { get; set; }

    [JsonProperty("targetType")]
    public required TargetType TargetType { get; set; }

    [JsonProperty("userId")]
    public required string UserId { get; set; }

    [JsonProperty("reactionType")]
    public required ReactionType ReactionType { get; set; }

    [JsonProperty("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// For Reply reactions, stores the postId (partition key for reply lookup)
    /// For Post reactions, this is null
    /// </summary>
    [JsonProperty("postId")]
    public string? PostId { get; set; }

    [JsonProperty("_etag")]
    public string? _etag { get; set; }
}
