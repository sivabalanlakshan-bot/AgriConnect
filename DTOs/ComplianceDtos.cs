using System.ComponentModel.DataAnnotations;

namespace AgriConnect.DTOs;

public class CreateComplianceReportDto
{
    [Required] public int SupplierId { get; set; }
    [Required] public string Title { get; set; } = string.Empty;
    [Required] public string Findings { get; set; } = string.Empty;
    public bool IsCompliant { get; set; }
}

public class ComplianceReportResponseDto
{
    public int Id { get; set; }
    public int OfficerId { get; set; }
    public int SupplierId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Findings { get; set; } = string.Empty;
    public bool IsCompliant { get; set; }
    public DateTime CreatedAt { get; set; }
}
