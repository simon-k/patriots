using Microsoft.Azure.Cosmos;

namespace PatriotsSocial.Infrastructure.CosmosDb;

public class CosmosDbConfig
{
    private readonly CosmosClient _cosmosClient;
    private Database? _database;

    public CosmosDbConfig(string connectionString, string databaseName)
    {
        _cosmosClient = new CosmosClient(connectionString);
        DatabaseName = databaseName;
    }

    public string DatabaseName { get; }

    public async Task<Database> GetDatabaseAsync()
    {
        if (_database == null)
        {
            _database = await _cosmosClient.CreateDatabaseIfNotExistsAsync(DatabaseName);
        }
        return _database;
    }

    public async Task<Container> GetContainerAsync(string containerName, string partitionKeyPath)
    {
        var database = await GetDatabaseAsync();
        var containerResponse = await database.CreateContainerIfNotExistsAsync(
            containerName,
            partitionKeyPath);
        return containerResponse.Container;
    }
}
