namespace FarmerService.Entities
{
    public class FarmerOrder
    {
        public int Id { get; set; }

        public int FarmerId { get; set; }

        public int SupplierId { get; set; }

        public int QuotationId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Confirmed";

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public Farmer? Farmer { get; set; }
    }
}