namespace SupplierService.Models;

public enum RequestStatus
{
    Open,
    Closed
}

public class SupplyRequest
{
    public int Id { get; set; }
    public int ExternalRequestId { get; set; }
    public int FarmerId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string DeliveryLocation { get; set; } = string.Empty;
    public DateTime PreferredDate { get; set; }
    public RequestStatus Status { get; set; } = RequestStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
