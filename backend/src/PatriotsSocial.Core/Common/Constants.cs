namespace PatriotsSocial.Core.Common;

public static class Constants
{
    // Patriots Brand Colors
    public const string PatriotsNavy = "#002244";
    public const string PatriotsRed = "#C60C30";
    public const string PatriotsSilver = "#B0B7BC";

    // Content Limits
    public const int MaxPostLength = 5000;
    public const int MaxReplyLength = 2000;
    public const int MaxBioLength = 500;
    public const int MaxUsernameLength = 20;
    public const int MinUsernameLength = 3;
    public const int MinPasswordLength = 8;

    // File Size Limits
    public const int MaxProfilePictureSize = 5 * 1024 * 1024; // 5MB
    public const int ProfilePictureSize = 400; // 400x400px

    // BCrypt
    public const int BcryptWorkFactor = 12;

    // JWT
    public const int JwtExpirationHours = 24;

    // Pagination
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    // Reaction Types
    public static readonly string[] ReactionTypes = { "like", "love", "celebrate", "insightful" };
}
