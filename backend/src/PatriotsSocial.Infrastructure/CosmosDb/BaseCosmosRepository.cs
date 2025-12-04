using Microsoft.Azure.Cosmos;
using PatriotsSocial.Core.Entities;
using PatriotsSocial.Core.Repositories;

namespace PatriotsSocial.Infrastructure.CosmosDb;

/// <summary>
/// Base repository implementation for CosmosDB operations
/// Provides common CRUD operations using CosmosDB SDK
/// </summary>
/// <typeparam name="T">Entity type that implements IEntity</typeparam>
public abstract class BaseCosmosRepository<T> : IRepository<T> where T : class, IEntity
{
    /// <summary>
    /// CosmosDB container for this repository
    /// </summary>
    protected readonly Container _container;

    /// <summary>
    /// Initialize repository with CosmosDB container
    /// </summary>
    /// <param name="container">CosmosDB container instance</param>
    protected BaseCosmosRepository(Container container)
    {
        _container = container;
    }

    /// <summary>
    /// Get entity by ID and partition key
    /// </summary>
    /// <param name="id">Entity ID</param>
    /// <param name="partitionKey">CosmosDB partition key</param>
    /// <returns>Entity if found, null if not found</returns>
    public virtual async Task<T?> GetByIdAsync(string id, string partitionKey)
    {
        try
        {
            var response = await _container.ReadItemAsync<T>(
                id,
                new PartitionKey(partitionKey));
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    /// <summary>
    /// Get all entities within a partition
    /// </summary>
    /// <param name="partitionKey">CosmosDB partition key to query</param>
    /// <returns>Collection of all entities in the partition</returns>
    public virtual async Task<IEnumerable<T>> GetAllAsync(string partitionKey)
    {
        var query = new QueryDefinition("SELECT * FROM c");
        var iterator = _container.GetItemQueryIterator<T>(
            query,
            requestOptions: new QueryRequestOptions
            {
                PartitionKey = new PartitionKey(partitionKey)
            });

        var results = new List<T>();
        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            results.AddRange(response);
        }
        return results;
    }

    /// <summary>
    /// Create new entity in CosmosDB
    /// </summary>
    /// <param name="entity">Entity to create</param>
    /// <param name="partitionKey">CosmosDB partition key</param>
    /// <returns>Created entity</returns>
    public virtual async Task<T> CreateAsync(T entity, string partitionKey)
    {
        var response = await _container.CreateItemAsync(
            entity,
            new PartitionKey(partitionKey));
        return response.Resource;
    }

    public virtual async Task<T> UpdateAsync(T entity, string partitionKey)
    {
        var response = await _container.ReplaceItemAsync(
            entity,
            entity.Id,
            new PartitionKey(partitionKey),
            new ItemRequestOptions { IfMatchEtag = entity._etag });
        return response.Resource;
    }

    public virtual async Task DeleteAsync(string id, string partitionKey)
    {
        await _container.DeleteItemAsync<T>(
            id,
            new PartitionKey(partitionKey));
    }

    public virtual async Task<bool> ExistsAsync(string id, string partitionKey)
    {
        var item = await GetByIdAsync(id, partitionKey);
        return item != null;
    }
}
