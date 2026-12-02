using Microsoft.AspNetCore.Mvc;

namespace ChapterApi.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "online", application = "Chapter API" });
}
