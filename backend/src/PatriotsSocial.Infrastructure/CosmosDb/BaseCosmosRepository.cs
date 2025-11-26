using Microsoft.Azure.Cosmos;
using PatriotsSocial.Core.Entities;
using PatriotsSocial.Core.Repositories;

namespace PatriotsSocial.Infrastructure.CosmosDb;

public abstract class BaseCosmosRepository<T> : IRepository<T> where T : class, IEntity
{
    protected readonly Container _container;

    protected BaseCosmosRepository(Container container)
    {
        _container = container;
    }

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
