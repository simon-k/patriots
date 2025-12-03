using Microsoft.AspNetCore.Mvc;
using PatriotsSocial.Infrastructure.CosmosDb;

namespace PatriotsSocial.Api.Controllers;

/// <summary>
/// Health check controller for monitoring API and dependency status
/// Used by Azure App Service health probes and monitoring systems
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly CosmosDbConfig _cosmosDbConfig;

    /// <summary>
    /// Initialize health controller with CosmosDB configuration
    /// </summary>
    public HealthController(CosmosDbConfig cosmosDbConfig)
    {
        _cosmosDbConfig = cosmosDbConfig;
    }

    /// <summary>
    /// Perform health check on API and dependencies (CosmosDB)
    /// </summary>
    /// <returns>Health status including timestamp, service info, and dependency checks</returns>
    /// <response code="200">Service is healthy</response>
    /// <response code="503">Service or dependencies are unhealthy</response>
    [HttpGet]
    public async Task<IActionResult> GetHealth()
    {
        var checks = new Dictionary<string, object>
        {
            ["timestamp"] = DateTime.UtcNow,
            ["service"] = "PatriotsSocial.Api",
            ["version"] = "1.0.0"
        };

        // Check CosmosDB connection
        try
        {
            await _cosmosDbConfig.GetDatabaseAsync();
            checks["cosmosdb"] = "healthy";
        }
        catch (Exception ex)
        {
            checks["cosmosdb"] = new
            {
                status = "unhealthy",
                error = ex.Message
            };
            
            return StatusCode(503, new
            {
                status = "unhealthy",
                checks
            });
        }

        return Ok(new
        {
            status = "healthy",
            checks
        });
    }
}
