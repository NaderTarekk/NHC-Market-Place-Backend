namespace MarketPlace.Domain.DTOs
{
    // Application/DTOs/MerchantWithdrawalDto.cs
    public class MerchantWithdrawalSummaryDto
    {
        public int MerchantId { get; set; }
        public string MerchantName { get; set; }
        public decimal TotalEarnings { get; set; }        // إجمالي الأرباح
        public decimal TotalWithdrawn { get; set; }       // إجمالي المسحوب
        public decimal AvailableBalance { get; set; }     // المتاح للسحب
    }

    public class CreateWithdrawalDto
    {
        public int MerchantId { get; set; }
        public decimal Amount { get; set; }
        public string? Notes { get; set; }
    }

    public class WithdrawalHistoryDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime WithdrawalDate { get; set; }
        public string AdminName { get; set; }
        public string? Notes { get; set; }
    }
}
