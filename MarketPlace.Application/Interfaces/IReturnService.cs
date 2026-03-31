using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Enums;

namespace MarketPlace.Application.Interfaces
{
    public interface IReturnService
    {
        #region Customer

        /// <summary>
        /// العميل يطلب إرجاع منتجات
        /// </summary>
        Task<ApiResponse<ReturnRequestDetailsDto>> CreateReturnRequest(string customerId, CreateReturnRequestDto dto);

        /// <summary>
        /// العميل يشوف طلبات الإرجاع بتاعته
        /// </summary>
        Task<ApiResponse<List<ReturnRequestListDto>>> GetCustomerReturns(string customerId);

        /// <summary>
        /// العميل يشوف تفاصيل طلب إرجاع
        /// </summary>
        Task<ApiResponse<ReturnRequestDetailsDto>> GetReturnDetails(int returnId, string? userId = null);

        /// <summary>
        /// العميل يلغي طلب الإرجاع (لو لسه Pending)
        /// </summary>
        Task<ApiResponse> CancelReturnRequest(int returnId, string customerId);

        /// <summary>
        /// العميل يختار طريقة الاسترداد
        /// </summary>
        Task<ApiResponse> SelectRefundMethod(int returnId, string customerId, RefundMethod method);

        #endregion

        #region Vendor

        /// <summary>
        /// التاجر يشوف طلبات الإرجاع اللي عليه
        /// </summary>
        Task<ApiResponse<List<VendorReturnDto>>> GetVendorReturns(string vendorId, ReturnStatus? status = null);

        /// <summary>
        /// التاجر يوافق أو يرفض طلب الإرجاع
        /// </summary>
        Task<ApiResponse> VendorRespondToReturn(string vendorId, VendorReturnResponseDto dto);

        /// <summary>
        /// إحصائيات المرتجعات للتاجر
        /// </summary>
        Task<ApiResponse<ReturnStatisticsDto>> GetVendorReturnStatistics(string vendorId);

        #endregion

        #region Admin

        /// <summary>
        /// الأدمن يشوف كل طلبات الإرجاع
        /// </summary>
        Task<PagedResponse<List<ReturnRequestListDto>>> GetAllReturns(ReturnFilterDto filter);

        /// <summary>
        /// الأدمن يوافق أو يرفض طلب الإرجاع
        /// </summary>
        Task<ApiResponse> AdminRespondToReturn(string adminId, AdminReturnResponseDto dto);

        /// <summary>
        /// الأدمن يعين مندوب لاستلام المرتجع
        /// </summary>
        Task<ApiResponse> AssignReturnAgent(AssignReturnAgentDto dto);

        /// <summary>
        /// تسجيل وصول المرتجع للمخزن
        /// </summary>
        Task<ApiResponse> MarkReturnReceivedInWarehouse(int returnId, string employeeId);

        /// <summary>
        /// تسجيل نتيجة فحص المرتجع
        /// </summary>
        Task<ApiResponse> RecordInspectionResult(string inspectorId, ReturnInspectionDto dto);

        /// <summary>
        /// معالجة الاسترداد
        /// </summary>
        Task<ApiResponse> ProcessRefund(string adminId, ProcessRefundDto dto);

        /// <summary>
        /// إحصائيات المرتجعات العامة
        /// </summary>
        Task<ApiResponse<ReturnStatisticsDto>> GetReturnStatistics(DateTime? fromDate = null, DateTime? toDate = null);

        #endregion

        #region Delivery Agent

        /// <summary>
        /// المندوب يشوف مهام استلام المرتجعات
        /// </summary>
        Task<ApiResponse<List<ReturnPickupTaskDto>>> GetAgentReturnTasks(string agentId);

        /// <summary>
        /// المندوب يأكد استلام المرتجع من العميل
        /// </summary>
        Task<ApiResponse> ConfirmReturnPickup(int returnId, string agentId);

        /// <summary>
        /// المندوب يسلم المرتجع للمخزن
        /// </summary>
        Task<ApiResponse> DeliverReturnToWarehouse(int returnId, string agentId);

        #endregion

        #region Helpers

        /// <summary>
        /// توليد باركود للمرتجع
        /// </summary>
        Task<string> GenerateReturnBarcode();

        /// <summary>
        /// التحقق إذا كان الطلب يمكن إرجاعه
        /// </summary>
        Task<ApiResponse<bool>> CanOrderBeReturned(int orderId, string customerId);

        #endregion
    }
}