using Microsoft.AspNetCore.Mvc;
using PatriotsSocial.Infrastructure.CosmosDb;

namespace PatriotsSocial.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly CosmosDbConfig _cosmosDbConfig;

    public HealthController(CosmosDbConfig cosmosDbConfig)
    {
        _cosmosDbConfig = cosmosDbConfig;
    }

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
