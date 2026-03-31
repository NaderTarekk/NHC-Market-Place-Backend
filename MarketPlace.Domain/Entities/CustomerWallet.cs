namespace MarketPlace.Domain.Entities
{
    public class CustomerWallet
    {
        public int Id { get; set; }

        public string CustomerId { get; set; } = string.Empty;
        public ApplicationUser Customer { get; set; } = null!;

        public decimal Balance { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<WalletTransaction> Transactions { get; set; } = new List<WalletTransaction>();
    }

    public class WalletTransaction
    {
        public int Id { get; set; }

        public int WalletId { get; set; }
        public CustomerWallet Wallet { get; set; } = null!;

        public WalletTransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public decimal BalanceBefore { get; set; }
        public decimal BalanceAfter { get; set; }

        public string Description { get; set; } = string.Empty;

        // Reference (ReturnRequest, Order, etc.)
        public string? ReferenceType { get; set; }  // "Return", "Order", "Manual"
        public int? ReferenceId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum WalletTransactionType
    {
        Credit = 0,   // إضافة
        Debit = 1     // خصم
    }
}
