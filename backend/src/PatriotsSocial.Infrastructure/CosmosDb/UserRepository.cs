using Microsoft.Azure.Cosmos;
using PatriotsSocial.Core.Entities;
using PatriotsSocial.Core.Repositories;
using UserEntity = PatriotsSocial.Core.Entities.User;

namespace PatriotsSocial.Infrastructure.CosmosDb;

/// <summary>
/// CosmosDB implementation of User repository
/// </summary>
public class UserRepository : BaseCosmosRepository<UserEntity>, IUserRepository
{
    public UserRepository(CosmosDbConfig config) 
        : base(config.GetContainerAsync("Users", "/id").GetAwaiter().GetResult())
    {
    }
    
    /// <summary>
    /// Find user by email address
    /// </summary>
    public async Task<UserEntity?> GetByEmailAsync(string email)
    {
        Console.WriteLine($"[UserRepository] GetByEmailAsync called with email: {email}");
        var query = new QueryDefinition(
            "SELECT * FROM c WHERE c.Email = @email AND c.IsDeleted = false")
            .WithParameter("@email", email);
            
        var iterator = _container.GetItemQueryIterator<UserEntity>(query);
        
        if (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            return response.FirstOrDefault();
        }
        
        return null;
    }
    
    /// <summary>
    /// Find user by username
    /// </summary>
    public async Task<UserEntity?> GetByUsernameAsync(string username)
    {
        Console.WriteLine($"[UserRepository] GetByUsernameAsync called with username: {username}");
        var query = new QueryDefinition(
            "SELECT * FROM c WHERE c.Username = @username AND c.IsDeleted = false")
            .WithParameter("@username", username);
            
        var iterator = _container.GetItemQueryIterator<UserEntity>(query);
        
        if (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            return response.FirstOrDefault();
        }
        
        return null;
    }
    
    /// <summary>
    /// Check if email already exists
    /// </summary>
    public async Task<bool> EmailExistsAsync(string email)
    {
        var user = await GetByEmailAsync(email);
        return user is not null;
    }
    
    /// <summary>
    /// Check if username already exists
    /// </summary>
    public async Task<bool> UsernameExistsAsync(string username)
    {
        var user = await GetByUsernameAsync(username);
        return user is not null;
    }
}
