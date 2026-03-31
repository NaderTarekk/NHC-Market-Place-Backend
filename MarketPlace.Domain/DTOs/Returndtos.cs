using MarketPlace.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPlace.Domain.DTOs
{
    /// <summary>
    /// طلب إنشاء مرتجع - من العميل
    /// </summary>
    public class CreateReturnRequestDto
    {
        public int OrderId { get; set; }
        public ReturnReason Reason { get; set; }
        public string? ReasonDetails { get; set; }
        public List<string>? Images { get; set; }
        public List<ReturnItemDto> Items { get; set; } = new List<ReturnItemDto>();
    }

    public class ReturnItemDto
    {
        public int OrderItemId { get; set; }
        public int Quantity { get; set; }
    }

    /// <summary>
    /// رد التاجر على طلب المرتجع
    /// </summary>
    public class VendorReturnResponseDto
    {
        public int ReturnRequestId { get; set; }
        public bool Approved { get; set; }
        public string? Notes { get; set; }
    }

    /// <summary>
    /// رد الأدمن على طلب المرتجع
    /// </summary>
    public class AdminReturnResponseDto
    {
        public int ReturnRequestId { get; set; }
        public bool Approved { get; set; }
        public string? Notes { get; set; }
        public ReturnPickupType? PickupType { get; set; }
        public DateTime? ScheduledPickupDate { get; set; }
    }

    /// <summary>
    /// تعيين مندوب لاستلام المرتجع
    /// </summary>
    public class AssignReturnAgentDto
    {
        public int ReturnRequestId { get; set; }
        public string DeliveryAgentId { get; set; } = string.Empty;
        public DateTime ScheduledPickupDate { get; set; }
    }

    /// <summary>
    /// نتيجة فحص المرتجع
    /// </summary>
    public class ReturnInspectionDto
    {
        public int ReturnRequestId { get; set; }
        public bool Passed { get; set; }
        public string? Notes { get; set; }
        public List<ItemInspectionDto>? ItemsInspection { get; set; }
    }

    public class ItemInspectionDto
    {
        public int ReturnItemId { get; set; }
        public bool Passed { get; set; }
        public string? Notes { get; set; }
        public bool ReturnToStock { get; set; }
    }

    /// <summary>
    /// معالجة الاسترداد
    /// </summary>
    public class ProcessRefundDto
    {
        public int ReturnRequestId { get; set; }
        public RefundMethod Method { get; set; }
        public decimal? CustomRefundAmount { get; set; }  // لو عايز يعدل المبلغ
    }

    /// <summary>
    /// فلتر البحث في المرتجعات
    /// </summary>
    public class ReturnFilterDto
    {
        public ReturnStatus? Status { get; set; }
        public string? CustomerId { get; set; }
        public string? VendorId { get; set; }
        public ReturnReason? Reason { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    #region Response DTOs

    /// <summary>
    /// تفاصيل طلب المرتجع الكاملة
    /// </summary>
    public class ReturnRequestDetailsDto
    {
        public int Id { get; set; }
        public string ReturnBarcode { get; set; } = string.Empty;

        // Order Info
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;

        // Customer Info
        public string CustomerId { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;

        // Reason
        public ReturnReason Reason { get; set; }
        public string ReasonAr { get; set; } = string.Empty;
        public string? ReasonDetails { get; set; }
        public List<string> Images { get; set; } = new List<string>();

        // Status
        public ReturnStatus Status { get; set; }
        public string StatusAr { get; set; } = string.Empty;

        // Vendor Response
        public bool? VendorApproval { get; set; }
        public string? VendorNotes { get; set; }
        public DateTime? VendorResponseAt { get; set; }

        // Admin Response
        public bool? AdminApproval { get; set; }
        public string? AdminNotes { get; set; }
        public string? AdminName { get; set; }
        public DateTime? AdminResponseAt { get; set; }

        // Pickup Info
        public ReturnPickupType? PickupType { get; set; }
        public string? DeliveryAgentName { get; set; }
        public string? DeliveryAgentPhone { get; set; }
        public DateTime? ScheduledPickupDate { get; set; }
        public DateTime? PickedUpAt { get; set; }
        public DateTime? ReceivedInWarehouseAt { get; set; }

        // Inspection
        public bool? InspectionPassed { get; set; }
        public string? InspectionNotes { get; set; }
        public DateTime? InspectedAt { get; set; }

        // Refund
        public RefundMethod? RefundMethod { get; set; }
        public decimal RefundAmount { get; set; }
        public decimal ShippingDeduction { get; set; }
        public decimal TotalRefund { get; set; }
        public DateTime? RefundedAt { get; set; }

        // Timestamps
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Items
        public List<ReturnItemDetailsDto> Items { get; set; } = new List<ReturnItemDetailsDto>();
    }

    /// <summary>
    /// تفاصيل منتج مرتجع
    /// </summary>
    public class ReturnItemDetailsDto
    {
        public int Id { get; set; }
        public int OrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductNameAr { get; set; } = string.Empty;
        public string ProductNameEn { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public string? VariantInfo { get; set; }
        public int Quantity { get; set; }
        public int OriginalQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
        public string VendorId { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public bool? ItemInspectionPassed { get; set; }
        public string? ItemInspectionNotes { get; set; }
        public bool ReturnedToStock { get; set; }
    }

    /// <summary>
    /// قائمة المرتجعات (مختصرة)
    /// </summary>
    public class ReturnRequestListDto
    {
        public int Id { get; set; }
        public string ReturnBarcode { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public ReturnReason Reason { get; set; }
        public string ReasonAr { get; set; } = string.Empty;
        public ReturnStatus Status { get; set; }
        public string StatusAr { get; set; } = string.Empty;
        public int ItemsCount { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool NeedsVendorAction { get; set; }
        public bool NeedsAdminAction { get; set; }
    }

    /// <summary>
    /// مرتجعات التاجر
    /// </summary>
    public class VendorReturnDto
    {
        public int Id { get; set; }
        public string ReturnBarcode { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public ReturnReason Reason { get; set; }
        public string ReasonAr { get; set; } = string.Empty;
        public string? ReasonDetails { get; set; }
        public List<string> Images { get; set; } = new List<string>();
        public ReturnStatus Status { get; set; }
        public string StatusAr { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool CanRespond { get; set; }
        public List<ReturnItemDetailsDto> Items { get; set; } = new List<ReturnItemDetailsDto>();
    }

    /// <summary>
    /// مهمة استلام مرتجع للمندوب
    /// </summary>
    public class ReturnPickupTaskDto
    {
        public int ReturnRequestId { get; set; }
        public string ReturnBarcode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;
        public DateTime ScheduledPickupDate { get; set; }
        public int ItemsCount { get; set; }
        public ReturnStatus Status { get; set; }
        public string StatusAr { get; set; } = string.Empty;
    }

    /// <summary>
    /// إحصائيات المرتجعات
    /// </summary>
    public class ReturnStatisticsDto
    {
        public int TotalReturns { get; set; }
        public int PendingReturns { get; set; }
        public int ApprovedReturns { get; set; }
        public int RejectedReturns { get; set; }
        public int CompletedReturns { get; set; }
        public decimal TotalRefundedAmount { get; set; }
        public decimal AverageProcessingDays { get; set; }
        public Dictionary<ReturnReason, int> ReasonBreakdown { get; set; } = new Dictionary<ReturnReason, int>();
    }

    #endregion

    public static class ReturnStatusHelper
    {
        public static string GetArabicStatus(ReturnStatus status)
        {
            return status switch
            {
                ReturnStatus.Pending => "في انتظار موافقة التاجر",
                ReturnStatus.VendorApproved => "التاجر وافق - في انتظار الإدارة",
                ReturnStatus.VendorRejected => "التاجر رفض",
                ReturnStatus.AdminApproved => "تمت الموافقة",
                ReturnStatus.AdminRejected => "مرفوض",
                ReturnStatus.PickupScheduled => "تم جدولة الاستلام",
                ReturnStatus.PickedUp => "تم الاستلام",
                ReturnStatus.InWarehouse => "في المخزن",
                ReturnStatus.InspectionPassed => "تم الفحص - مقبول",
                ReturnStatus.InspectionFailed => "تم الفحص - مرفوض",
                ReturnStatus.RefundProcessing => "جاري الاسترداد",
                ReturnStatus.RefundCompleted => "تم الاسترداد",
                ReturnStatus.Cancelled => "ملغي",
                _ => "غير معروف"
            };
        }

        public static string GetArabicReason(ReturnReason reason)
        {
            return reason switch
            {
                ReturnReason.DamagedProduct => "منتج تالف",
                ReturnReason.WrongProduct => "منتج غلط",
                ReturnReason.NotSatisfied => "غير راضي عن المنتج",
                ReturnReason.NotAsDescribed => "لم يطابق الوصف",
                ReturnReason.Other => "سبب آخر",
                _ => "غير معروف"
            };
        }
    }
}
