using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PatriotsSocial.Infrastructure.CosmosDb;
using Testcontainers.CosmosDb;

namespace PatriotsSocial.Api.Tests.Fixtures;

/// <summary>
/// Integration test fixture for API tests with CosmosDB emulator
/// </summary>
public class IntegrationTestFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    private CosmosDbContainer? _cosmosContainer;
    
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the actual CosmosDbConfig
            services.RemoveAll<CosmosDbConfig>();
            
            // Add test CosmosDB configuration
            if (_cosmosContainer != null)
            {
                var testConfig = new CosmosDbConfig(
                    _cosmosContainer.GetConnectionString(),
                    "PatriotsSocialTest"
                );
                services.AddSingleton(testConfig);
            }
        });
    }
    
    public async Task InitializeAsync()
    {
        _cosmosContainer = new CosmosDbBuilder()
            .WithImage("mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator:latest")
            .Build();
            
        await _cosmosContainer.StartAsync();
    }
    
    public new async Task DisposeAsync()
    {
        if (_cosmosContainer != null)
        {
            await _cosmosContainer.DisposeAsync();
        }
        await base.DisposeAsync();
    }
}
