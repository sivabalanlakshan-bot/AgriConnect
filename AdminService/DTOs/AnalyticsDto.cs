namespace AdminService.DTOs;

public class AnalyticsSummaryDto
{
    public Dictionary<string, int> UsersByRole { get; set; } = new();
    public int ActiveUsers { get; set; }
    public int InactiveUsers { get; set; }
    public Dictionary<string, int> TransactionsByStatus { get; set; } = new();
    public decimal CompletedTransactionValue { get; set; }
    public Dictionary<string, int> ActivityByService { get; set; } = new();
}
