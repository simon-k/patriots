namespace PatriotsSocial.Api.Models.Auth;

/// <summary>
/// Request model for user registration
/// </summary>
public class RegisterRequest
{
    /// <summary>
    /// User's email address (must be valid format and unique)
    /// </summary>
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// Username (3-20 characters, alphanumeric and underscore only, must be unique)
    /// </summary>
    public string Username { get; set; } = string.Empty;
    
    /// <summary>
    /// Password (minimum 8 characters)
    /// </summary>
    public string Password { get; set; } = string.Empty;
}
