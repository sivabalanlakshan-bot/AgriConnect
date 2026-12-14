namespace FarmerService.DTOs
{
    public class UpdateCropListingDto
    {
        public string CropName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal PricePerUnit { get; set; }
        public string Location { get; set; } = string.Empty;
        public DateTime HarvestDate { get; set; }
    }
}