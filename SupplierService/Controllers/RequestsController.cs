using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierService.DTOs;
using SupplierService.IServices;
using SupplierService.Models;

namespace SupplierService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RequestsController : ControllerBase
{
    private readonly IRequestService _service;

    public RequestsController(IRequestService service)
    {
        _service = service;
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Create(CreateSupplyRequestDto dto)
    {
        var (result, error) = await _service.CreateAsync(dto);
        if (error == "AlreadyExists")
            return Conflict(new { message = "This supply request is already registered" });
        return Ok(result);
    }

    [Authorize(Roles = "Supplier")]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] RequestStatus? status)
    {
        return Ok(await _service.GetAllAsync(status));
    }
}
