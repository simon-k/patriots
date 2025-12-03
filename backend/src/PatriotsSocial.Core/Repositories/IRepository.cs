namespace PatriotsSocial.Core.Repositories;

/// <summary>
/// Generic repository interface for data access operations
/// </summary>
/// <typeparam name="T">Entity type that must be a class</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Retrieve an entity by its unique identifier
    /// </summary>
    /// <param name="id">Unique identifier of the entity</param>
    /// <param name="partitionKey">CosmosDB partition key for efficient querying</param>
    /// <returns>Entity if found, null otherwise</returns>
    Task<T?> GetByIdAsync(string id, string partitionKey);
    
    /// <summary>
    /// Retrieve all entities within a partition
    /// </summary>
    /// <param name="partitionKey">CosmosDB partition key to scope the query</param>
    /// <returns>Collection of all entities in the partition</returns>
    Task<IEnumerable<T>> GetAllAsync(string partitionKey);
    
    /// <summary>
    /// Create a new entity in the database
    /// </summary>
    /// <param name="entity">Entity to create</param>
    /// <param name="partitionKey">CosmosDB partition key for the entity</param>
    /// <returns>Created entity with generated ID and metadata</returns>
    Task<T> CreateAsync(T entity, string partitionKey);
    
    /// <summary>
    /// Update an existing entity
    /// </summary>
    /// <param name="entity">Entity with updated properties</param>
    /// <param name="partitionKey">CosmosDB partition key for the entity</param>
    /// <returns>Updated entity</returns>
    Task<T> UpdateAsync(T entity, string partitionKey);
    
    /// <summary>
    /// Delete an entity from the database
    /// </summary>
    /// <param name="id">Unique identifier of the entity to delete</param>
    /// <param name="partitionKey">CosmosDB partition key for the entity</param>
    Task DeleteAsync(string id, string partitionKey);
    
    /// <summary>
    /// Check if an entity exists in the database
    /// </summary>
    /// <param name="id">Unique identifier to check</param>
    /// <param name="partitionKey">CosmosDB partition key to scope the check</param>
    /// <returns>True if entity exists, false otherwise</returns>
    Task<bool> ExistsAsync(string id, string partitionKey);
}
