namespace AgriConnect.DTOs;

public class DashboardDto
{
    public int PendingRequests { get; set; }
    public int ApprovedByMe { get; set; }
    public int RejectedByMe { get; set; }
    public int MyComplianceReports { get; set; }
    public int MyRecommendations { get; set; }
}
