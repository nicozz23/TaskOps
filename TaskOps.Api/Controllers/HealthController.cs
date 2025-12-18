using Microsoft.AspNetCore.Mvc;

namespace TaskOps.Api.Controllers;

[ApiController]
[Route("api/health")]
[Tags("Health Check")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHealth()
    {
        return Ok(new { status = "ok" });
    }
}
