using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierService.DTOs;
using SupplierService.IServices;

namespace SupplierService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Supplier")]
public class DeliveriesController : ControllerBase
{
    private readonly IDeliveryService _service;

    public DeliveriesController(IDeliveryService service)
    {
        _service = service;
    }

    private int SupplierId => int.Parse(User.FindFirst("id")!.Value);

    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        return Ok(await _service.GetMineAsync(SupplierId));
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateDeliveryStatusDto dto)
    {
        var (result, error) = await _service.UpdateStatusAsync(SupplierId, id, dto.Status, dto.Notes);

        if (error == "NotFound")
            return NotFound(new { message = "Delivery not found" });
        if (error == "InvalidStatus")
            return BadRequest(new { message = "Status can only move forward: Pending, Dispatched, Delivered" });

        return Ok(result);
    }
}
