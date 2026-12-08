using Microsoft.AspNetCore.Mvc;

namespace MiniHotel.API.Controllers;

// Simpelt endpoint til at tjekke, at API'et kører: GET /api/health
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { status = "OK", utcTime = DateTime.UtcNow });
    }
}
