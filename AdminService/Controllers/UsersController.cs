using AdminService.DTOs;
using AdminService.IServices;
using AdminService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IUserManagementService _service;

    public UsersController(IUserManagementService service)
    {
        _service = service;
    }

    private string AdminEmail => User.FindFirst("email")?.Value ?? "admin";

    [HttpPost]
    public async Task<IActionResult> Create(CreateManagedUserDto dto)
    {
        var (result, error) = await _service.CreateAsync(dto, AdminEmail);
        if (error == "AlreadyExists")
            return Conflict(new { message = "This user is already registered for this role" });

        return CreatedAtAction(nameof(GetById), new { id = result!.Id }, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] UserRole? role, [FromQuery] bool? isActive)
    {
        return Ok(await _service.GetAllAsync(role, isActive));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null)
            return NotFound(new { message = "User not found" });
        return Ok(result);
    }

    [HttpPut("{id}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        var result = await _service.SetActiveAsync(id, true, AdminEmail);
        if (result == null)
            return NotFound(new { message = "User not found" });
        return Ok(result);
    }

    [HttpPut("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var result = await _service.SetActiveAsync(id, false, AdminEmail);
        if (result == null)
            return NotFound(new { message = "User not found" });
        return Ok(result);
    }
}
