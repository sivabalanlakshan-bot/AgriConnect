using AgriConnect.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Officer")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var officerId = int.Parse(User.FindFirst("id")!.Value);
        return Ok(await _service.GetAsync(officerId));
    }
}
