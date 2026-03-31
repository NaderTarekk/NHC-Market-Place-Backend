namespace MarketPlace.Domain.DTOs
{
    public class AddCartItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
        public string? SelectedSize { get; set; }
        public string? SelectedColor { get; set; }
        public decimal? PriceAdjustment { get; set; }
    }

    public class CartItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductNameAr { get; set; } = string.Empty;
        public string ProductNameEn { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public int Quantity { get; set; }
        public int Stock { get; set; }
        //public decimal Total => Price * Quantity;
        public string? SelectedSize { get; set; }
        public string? SelectedColor { get; set; }
        public bool HasVariants { get; set; }
        public decimal PriceAdjustment { get; set; }
        public decimal FinalPrice => Price + PriceAdjustment;
        public decimal Total => FinalPrice * Quantity;
    }

    public class CartResponseDto
    {
        public List<CartItemDto> Items { get; set; } = new();
        public int TotalItems => Items.Sum(i => i.Quantity);
        public decimal SubTotal => Items.Sum(i => i.Total);
    }
}
