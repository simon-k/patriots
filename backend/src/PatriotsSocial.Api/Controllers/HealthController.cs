using Microsoft.AspNetCore.Mvc;

namespace PatriotsSocial.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHealth()
    {
        return Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow,
            service = "PatriotsSocial.Api",
            version = "1.0.0"
        });
    }
}
