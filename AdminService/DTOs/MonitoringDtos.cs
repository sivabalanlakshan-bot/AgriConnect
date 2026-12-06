using System.ComponentModel.DataAnnotations;
using AdminService.Models;

namespace AdminService.DTOs;

public class CreateActivityLogDto
{
    [Required] public string ServiceName { get; set; } = string.Empty;
    [Required] public string Action { get; set; } = string.Empty;
    [Required] public string PerformedBy { get; set; } = string.Empty;
    public string? Details { get; set; }
}

public class ActivityLogResponseDto
{
    public int Id { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = string.Empty;
    public string? Details { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateTransactionDto
{
    [Required] public int SupplyRequestId { get; set; }
    [Required] public int FarmerId { get; set; }
    [Required] public int SupplierId { get; set; }
    [Range(0.01, double.MaxValue)] public decimal Amount { get; set; }
}

public class UpdateTransactionStatusDto
{
    [Required] public TransactionStatus Status { get; set; }
}

public class TransactionResponseDto
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public int FarmerId { get; set; }
    public int SupplierId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
