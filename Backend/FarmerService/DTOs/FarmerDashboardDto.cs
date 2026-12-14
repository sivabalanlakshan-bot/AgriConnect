namespace FarmerService.DTOs
{
    public class FarmerDashboardDto
    {
        public int FarmerId { get; set; }

        public string FarmerName { get; set; } = string.Empty;

        public int TotalSupplyRequests { get; set; }

        public int TotalCropListings { get; set; }

        public int TotalOrders { get; set; }
    }
}