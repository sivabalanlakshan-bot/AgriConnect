namespace FarmerService.Entities
{
    public class SupplyRequest
    {
        public int Id { get; set; }

        public int FarmerId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public string DeliveryLocation { get; set; } = string.Empty;

        public DateTime PreferredDate { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Farmer? Farmer { get; set; }
    }
}