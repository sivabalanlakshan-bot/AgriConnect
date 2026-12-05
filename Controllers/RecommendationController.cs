using AgriConnect.DTOs;
using AgriConnect.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Officer")]
public class RecommendationController : ControllerBase
{
    private readonly IRecommendationService _service;

    public RecommendationController(IRecommendationService service)
    {
        _service = service;
    }

    private int OfficerId => int.Parse(User.FindFirst("id")!.Value);

    [HttpPost]
    public async Task<IActionResult> Create(CreateRecommendationDto dto)
    {
        var result = await _service.CreateAsync(OfficerId, dto);
        return Ok(result);
    }

    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        return Ok(await _service.GetByOfficerAsync(OfficerId));
    }

    [HttpGet("farmer/{farmerId}")]
    public async Task<IActionResult> GetByFarmer(int farmerId)
    {
        return Ok(await _service.GetByFarmerAsync(farmerId));
    }
}
