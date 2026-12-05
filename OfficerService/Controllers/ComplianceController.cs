using AgriConnect.DTOs;
using AgriConnect.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Officer")]
public class ComplianceController : ControllerBase
{
    private readonly IComplianceService _service;

    public ComplianceController(IComplianceService service)
    {
        _service = service;
    }

    private int OfficerId => int.Parse(User.FindFirst("id")!.Value);

    [HttpPost]
    public async Task<IActionResult> Create(CreateComplianceReportDto dto)
    {
        var result = await _service.CreateAsync(OfficerId, dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null)
            return NotFound(new { message = "Compliance report not found" });
        return Ok(result);
    }

    [HttpGet("supplier/{supplierId}")]
    public async Task<IActionResult> GetBySupplier(int supplierId)
    {
        return Ok(await _service.GetBySupplierAsync(supplierId));
    }
}
