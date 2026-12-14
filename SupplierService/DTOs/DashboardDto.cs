namespace SupplierService.DTOs;

public class DashboardDto
{
    public int OpenRequests { get; set; }
    public int QuotationsSubmitted { get; set; }
    public int QuotationsAccepted { get; set; }
    public int DeliveriesPending { get; set; }
    public int DeliveriesDispatched { get; set; }
    public int DeliveriesDelivered { get; set; }
    public int InventoryItems { get; set; }
    public int LowStockItems { get; set; }
}
