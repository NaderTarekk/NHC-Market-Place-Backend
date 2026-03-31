namespace MarketPlace.Domain.Entities
{
    public class Shelf
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty; // A01, A02, B01, B02
        public string? QRCode { get; set; } // QR Code للرف
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<WarehouseOrder> WarehouseOrders { get; set; } = new List<WarehouseOrder>();
    }
}
