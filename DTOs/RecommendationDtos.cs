using System.ComponentModel.DataAnnotations;

namespace AgriConnect.DTOs;

public class CreateRecommendationDto
{
    [Required] public int FarmerId { get; set; }
    [Required] public string Message { get; set; } = string.Empty;
}

public class RecommendationResponseDto
{
    public int Id { get; set; }
    public int OfficerId { get; set; }
    public int FarmerId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
