using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierService.DTOs;
using SupplierService.IServices;

namespace SupplierService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuotationsController : ControllerBase
{
    private readonly IQuotationService _service;

    public QuotationsController(IQuotationService service)
    {
        _service = service;
    }

    private int SupplierId => int.Parse(User.FindFirst("id")!.Value);

    [Authorize(Roles = "Supplier")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateQuotationDto dto)
    {
        var (result, error) = await _service.CreateAsync(SupplierId, dto);

        if (error == "RequestNotFound")
            return NotFound(new { message = "Supply request not found" });
        if (error == "RequestClosed")
            return Conflict(new { message = "This supply request is already closed" });
        if (error == "AlreadyQuoted")
            return Conflict(new { message = "You have already sent a quotation for this request" });

        return Ok(result);
    }

    [Authorize(Roles = "Supplier")]
    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        return Ok(await _service.GetMineAsync(SupplierId));
    }

    [AllowAnonymous]
    [HttpPut("{id}/accept")]
    public async Task<IActionResult> Accept(int id)
    {
        var (result, error) = await _service.AcceptAsync(id);

        if (error == "NotFound")
            return NotFound(new { message = "Quotation not found" });
        if (error == "NotSubmitted")
            return Conflict(new { message = "This quotation is no longer open" });

        return Ok(result);
    }
}
