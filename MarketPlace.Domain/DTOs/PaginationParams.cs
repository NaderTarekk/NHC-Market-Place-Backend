namespace MarketPlace.Domain.DTOs
{
    public class PaginationParams
    {
        private const int MaxPageSize = 50;
        private int _pageSize = 10;

        public int PageNumber { get; set; } = 1;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }
    }

    public class CategoryFilterParams : PaginationParams
    {
        public bool? IsActive { get; set; }
        public string? SearchTerm { get; set; }

        public bool? ParentOnly { get; set; }      // الرئيسية فقط
        public bool? ChildrenOnly { get; set; }    // الفرعية فقط
        public int? ParentId { get; set; }         // أبناء صنف معين
    }
}