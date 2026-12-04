using AgriConnect.DTOs;
using AgriConnect.IServices;
using AgriConnect.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VerificationController : ControllerBase
{
    private readonly IVerificationService _service;

    public VerificationController(IVerificationService service)
    {
        _service = service;
    }

    private int OfficerId => int.Parse(User.FindFirst("id")!.Value);

    // Farmer Service intha endpoint-ah call pannum (ippo test-ku open-ah vechirukkom)
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Create(CreateVerificationRequestDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [Authorize(Roles = "Officer")]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] VerificationStatus? status)
    {
        return Ok(await _service.GetAllAsync(status));
    }

    [Authorize(Roles = "Officer")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null)
            return NotFound(new { message = "Verification request not found" });
        return Ok(result);
    }

    [Authorize(Roles = "Officer")]
    [HttpPut("{id}/approve")]
    public async Task<IActionResult> Approve(int id, ReviewVerificationDto dto)
    {
        return await Review(id, VerificationStatus.Approved, dto.Remarks);
    }

    [Authorize(Roles = "Officer")]
    [HttpPut("{id}/reject")]
    public async Task<IActionResult> Reject(int id, ReviewVerificationDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Remarks))
            return BadRequest(new { message = "Remarks are required when rejecting" });

        return await Review(id, VerificationStatus.Rejected, dto.Remarks);
    }

    private async Task<IActionResult> Review(int id, VerificationStatus status, string? remarks)
    {
        var (result, error) = await _service.ReviewAsync(id, OfficerId, status, remarks);

        if (error == "NotFound")
            return NotFound(new { message = "Verification request not found" });
        if (error == "AlreadyReviewed")
            return Conflict(new { message = "This request has already been reviewed" });

        return Ok(result);
    }
}
