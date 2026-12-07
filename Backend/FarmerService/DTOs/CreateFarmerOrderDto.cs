namespace FarmerService.DTOs
{
    public class CreateFarmerOrderDto
    {
        public int SupplierId { get; set; }
        public int QuotationId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}