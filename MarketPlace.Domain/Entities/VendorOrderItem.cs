namespace MarketPlace.Domain.Entities
{
    public class VendorOrderItem
    {
        public int Id { get; set; }
        public string ItemBarcode { get; set; } = string.Empty; // ITEM-2024-XXXXXX

        // VendorOrder Reference
        public int VendorOrderId { get; set; }
        public VendorOrder VendorOrder { get; set; } = null!;

        // Original OrderItem Reference
        public int OrderItemId { get; set; }
        public OrderItem OrderItem { get; set; } = null!;

        // Product Info (copied)
        public int ProductId { get; set; }
        public string ProductNameAr { get; set; } = string.Empty;
        public string ProductNameEn { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
    }
}
