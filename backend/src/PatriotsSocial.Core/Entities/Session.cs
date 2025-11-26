namespace PatriotsSocial.Core.Entities;

/// <summary>
/// Session entity for tracking active user authentication sessions
/// </summary>
public class Session : IEntity
{
    public string Id { get; set; } = string.Empty;
    public string _etag { get; set; } = string.Empty;
    
    /// <summary>
    /// User ID this session belongs to
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    
    /// <summary>
    /// JWT token for this session
    /// </summary>
    public string Token { get; set; } = string.Empty;
    
    /// <summary>
    /// When the session/token expires
    /// </summary>
    public DateTime ExpiresAt { get; set; }
    
    /// <summary>
    /// When the session was created
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
