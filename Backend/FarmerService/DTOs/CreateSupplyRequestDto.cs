namespace FarmerService.DTOs
{
    public class CreateSupplyRequestDto
    {
        public string ItemName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string DeliveryLocation { get; set; } = string.Empty;
        public DateTime PreferredDate { get; set; }
    }
}