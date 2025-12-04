using Microsoft.Azure.Cosmos;

namespace PatriotsSocial.Infrastructure.CosmosDb;

public class CosmosDbConfig
{
    private readonly CosmosClient _cosmosClient;
    private Database? _database;

    public CosmosDbConfig(string connectionString, string databaseName)
    {
        var options = new CosmosClientOptions();
        
        // For development/testing with CosmosDB emulator, bypass SSL validation
        if (connectionString.Contains("localhost:8081", StringComparison.OrdinalIgnoreCase))
        {
            options.HttpClientFactory = () => new HttpClient(new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (_, _, _, _) => true
            });
            options.ConnectionMode = ConnectionMode.Gateway;
        }
        
        _cosmosClient = new CosmosClient(connectionString, options);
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
