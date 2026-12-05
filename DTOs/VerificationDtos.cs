using System.ComponentModel.DataAnnotations;
using AgriConnect.Models;

namespace AgriConnect.DTOs;

public class CreateVerificationRequestDto
{
    [Required] public int SupplyRequestId { get; set; }
    [Required] public int FarmerId { get; set; }
    [Required] public string CropType { get; set; } = string.Empty;
    [Range(0.01, double.MaxValue)] public decimal Quantity { get; set; }
}

public class ReviewVerificationDto
{
    public string? Remarks { get; set; }
}

public class VerificationResponseDto
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public int FarmerId { get; set; }
    public string CropType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? OfficerId { get; set; }
    public string? Remarks { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
