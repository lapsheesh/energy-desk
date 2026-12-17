using Microsoft.AspNetCore.Mvc;
[ApiController]
public class InfoController(InfoService info): ControllerBase {
    [HttpGet("/health")] public IActionResult Health()=>Ok(new { status="ok" });
    [HttpGet("/info")] public AppInfo Info()=>info.Read();
}
