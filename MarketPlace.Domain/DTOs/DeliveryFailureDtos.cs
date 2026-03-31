using MarketPlace.Domain.Entities;
using MarketPlace.Domain.Enums;

namespace MarketPlace.Domain.DTOs
{
    public class ReportDeliveryFailureDto
    {
        public int OrderId { get; set; }
        public int Reason { get; set; } // DeliveryFailureReason enum value
        public string? OtherReason { get; set; }
    }

    public class SetCustomerChoiceDto
    {
        public int FailureId { get; set; }
        public int CustomerChoice { get; set; } // DeliveryOption enum value
        public string? CustomerNotes { get; set; }
    }

    public class DeliveryFailureDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DeliveryFailureReason Reason { get; set; }
        public string ReasonAr { get; set; } = string.Empty;
        public string? OtherReason { get; set; }

        // ✅ Use DeliveryOption
        public DeliveryOption? CustomerChoice { get; set; }
        public string? CustomerChoiceAr { get; set; }

        public string? CustomerNotes { get; set; }
        public bool IsResolved { get; set; }
        public string ReportedById { get; set; } = string.Empty;
        public string ReportedByName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }

    public class VendorOrderListDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public int ItemsCount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "";
        public int VendorOrderId { get; set; }
        public VendorOrderStatus VendorOrderStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsVendorSeen { get; set; }
        public List<OrderItemResponseDto> Items { get; set; } = new();
    }

    public static class DeliveryFailureReasonHelper
    {
        public static string GetReasonAr(int reason)
        {
            return reason switch
            {
                0 => "العميل غير موجود",
                1 => "العنوان غير صحيح",
                2 => "العميل رفض الاستلام",
                3 => "العميل طلب التأجيل",
                4 => "الهاتف لا يرد",
                5 => "المنطقة يصعب الوصول إليها",
                99 => "سبب آخر",
                _ => "غير معروف"
            };
        }

        public static string GetReasonEn(int reason)
        {
            return reason switch
            {
                0 => "Customer Not Available",
                1 => "Wrong Address",
                2 => "Customer Refused",
                3 => "Customer Requested Delay",
                4 => "Phone Not Answered",
                5 => "Area Not Accessible",
                99 => "Other",
                _ => "Unknown"
            };
        }

        public static string GetChoiceAr(int choice)
        {
            return choice switch
            {
                0 => "استلام من المنزل",
                1 => "استلام من شركة الشحن",
                _ => "غير محدد"
            };
        }

        public static string GetChoiceEn(int choice)
        {
            return choice switch
            {
                0 => "Home Delivery",
                1 => "Pickup from Company",
                _ => "Not Specified"
            };
        }
    }
}
