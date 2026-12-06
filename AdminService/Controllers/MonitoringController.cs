using AdminService.DTOs;
using AdminService.IServices;
using AdminService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MonitoringController : ControllerBase
{
    private readonly IMonitoringService _service;

    public MonitoringController(IMonitoringService service)
    {
        _service = service;
    }

    [AllowAnonymous]
    [HttpPost("activity")]
    public async Task<IActionResult> LogActivity(CreateActivityLogDto dto)
    {
        return Ok(await _service.LogActivityAsync(dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("activity")]
    public async Task<IActionResult> GetActivities([FromQuery] string? serviceName, [FromQuery] int limit = 50)
    {
        return Ok(await _service.GetActivitiesAsync(serviceName, limit));
    }

    [AllowAnonymous]
    [HttpPost("transactions")]
    public async Task<IActionResult> RecordTransaction(CreateTransactionDto dto)
    {
        return Ok(await _service.RecordTransactionAsync(dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions([FromQuery] TransactionStatus? status)
    {
        return Ok(await _service.GetTransactionsAsync(status));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("transactions/{id}/status")]
    public async Task<IActionResult> UpdateTransactionStatus(int id, UpdateTransactionStatusDto dto)
    {
        var result = await _service.UpdateTransactionStatusAsync(id, dto.Status);
        if (result == null)
            return NotFound(new { message = "Transaction not found" });
        return Ok(result);
    }
}
