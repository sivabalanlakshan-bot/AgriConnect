using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierService.DTOs;
using SupplierService.IServices;

namespace SupplierService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Supplier")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _service;

    public InventoryController(IInventoryService service)
    {
        _service = service;
    }

    private int SupplierId => int.Parse(User.FindFirst("id")!.Value);

    [HttpPost]
    public async Task<IActionResult> Create(SaveInventoryItemDto dto)
    {
        var result = await _service.CreateAsync(SupplierId, dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync(SupplierId));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(SupplierId, id);
        if (result == null)
            return NotFound(new { message = "Item not found" });
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, SaveInventoryItemDto dto)
    {
        var result = await _service.UpdateAsync(SupplierId, id, dto);
        if (result == null)
            return NotFound(new { message = "Item not found" });
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(SupplierId, id);
        if (!deleted)
            return NotFound(new { message = "Item not found" });
        return NoContent();
    }
}
