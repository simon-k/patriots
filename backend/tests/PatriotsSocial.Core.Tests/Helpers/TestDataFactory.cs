using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Core.Tests.Helpers;

/// <summary>
/// Helper methods for creating test entities
/// </summary>
public static class TestDataFactory
{
    /// <summary>
    /// Create a test entity with default values
    /// </summary>
    public static T CreateEntity<T>(string? id = null) where T : IEntity, new()
    {
        return new T
        {
            Id = id ?? Guid.NewGuid().ToString(),
            _etag = Guid.NewGuid().ToString()
        };
    }
    
    /// <summary>
    /// Generate random email
    /// </summary>
    public static string GenerateEmail()
    {
        return $"test-{Guid.NewGuid()}@example.com";
    }
    
    /// <summary>
    /// Generate random username
    /// </summary>
    public static string GenerateUsername()
    {
        return $"testuser{Random.Shared.Next(1000, 9999)}";
    }
    
    /// <summary>
    /// Generate random content
    /// </summary>
    public static string GenerateContent(int length = 100)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 ";
        return new string(Enumerable.Range(0, length)
            .Select(_ => chars[Random.Shared.Next(chars.Length)])
            .ToArray());
    }
}
