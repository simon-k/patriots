namespace PatriotsSocial.Core.Repositories;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(string id, string partitionKey);
    Task<IEnumerable<T>> GetAllAsync(string partitionKey);
    Task<T> CreateAsync(T entity, string partitionKey);
    Task<T> UpdateAsync(T entity, string partitionKey);
    Task DeleteAsync(string id, string partitionKey);
    Task<bool> ExistsAsync(string id, string partitionKey);
}
