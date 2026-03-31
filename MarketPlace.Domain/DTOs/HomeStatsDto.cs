namespace MarketPlace.Domain.DTOs
{
    public class HomeStatsDto
    {
        public int TotalProducts { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalOrders { get; set; }
        public decimal SatisfactionRate { get; set; }
    }
}
