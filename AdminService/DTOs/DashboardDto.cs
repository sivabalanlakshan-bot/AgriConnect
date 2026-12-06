namespace AdminService.DTOs;

public class DashboardDto
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int TotalTransactions { get; set; }
    public decimal CompletedTransactionValue { get; set; }
    public int ActivityLast7Days { get; set; }
    public List<ActivityLogResponseDto> RecentActivities { get; set; } = new();
}
