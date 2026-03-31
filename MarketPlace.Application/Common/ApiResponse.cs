namespace MarketPlace.Application.Common
{
    // ✅ Generic Response للـ Data
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        // Factory Methods
        public static ApiResponse<T> SuccessResponse(T data, string message = "تم بنجاح")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data
            };
        }

        public static ApiResponse<T> FailureResponse(string message, List<string>? errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Errors = errors
            };
        }

        public static ApiResponse<T> ErrorResponse(string message)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default,
                Errors = new List<string> { message }
            };
        }
    }

    // ✅ Response بدون Data
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string>? Errors { get; set; }

        public static ApiResponse SuccessResponse(string message = "تم بنجاح")
        {
            return new ApiResponse { Success = true, Message = message };
        }

        public static ApiResponse FailureResponse(string message, List<string>? errors = null)
        {
            return new ApiResponse { Success = false, Message = message, Errors = errors };
        }
    }

    // ✅ Paginated Response - دمج النسختين
    public class PagedResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; } = default!;

        // ✅ دعم كلا النوعين من Pagination
        public PaginationInfo Pagination { get; set; } = new();

        // ✅ Factory Method للتوافق مع الكود القديم
        public static PagedResponse<T> SuccessResponse(
            T data,
            int currentPage,
            int pageSize,
            int totalCount,
            string message = "تم بنجاح")
        {
            return new PagedResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                Pagination = new PaginationInfo
                {
                    CurrentPage = currentPage,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                    HasPrevious = currentPage > 1,
                    HasNext = currentPage < (int)Math.Ceiling(totalCount / (double)pageSize)
                }
            };
        }
    }

    // ✅ Pagination Info - النسخة الموحدة اللي بتدعم الكود القديم والجديد
    public class PaginationInfo
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public bool HasPrevious { get; set; }
        public bool HasNext { get; set; }
    }

    // ✅ PaginationMeta - Alias للتوافق التام مع الكود القديم
    // يمكنك استخدام PaginationMeta أو PaginationInfo - كلاهما نفس الشيء
    public class PaginationMeta : PaginationInfo
    {
        // هذا الكلاس فارغ لأنه يرث كل شيء من PaginationInfo
        // موجود فقط للتوافق مع الكود القديم
    }
}