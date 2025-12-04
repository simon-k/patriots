using PatriotsSocial.Api.Models.User;

namespace PatriotsSocial.Api.Models.Auth;

/// <summary>
/// Response model for successful authentication (register/login)
/// </summary>
public class AuthResponse
{
    /// <summary>
    /// Authenticated user's profile information
    /// </summary>
    public UserProfile User { get; set; } = null!;
    
    /// <summary>
    /// JWT bearer token for API authentication (include in Authorization header)
    /// </summary>
    public string Token { get; set; } = string.Empty;
}
