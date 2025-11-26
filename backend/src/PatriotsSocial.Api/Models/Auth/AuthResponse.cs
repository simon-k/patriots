using PatriotsSocial.Api.Models.User;

namespace PatriotsSocial.Api.Models.Auth;

public class AuthResponse
{
    public UserProfile User { get; set; } = null!;
    public string Token { get; set; } = string.Empty;
}
