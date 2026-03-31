using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{

    public class CategoryRepo : ICategory
    {
        private readonly MarketPlaceDbContext _context;

        public CategoryRepo(MarketPlaceDbContext context)
        {
            _context = context;
        }

        // ✅ جلب الكل مع الفلترة
        public async Task<PagedResponse<List<CategoryResponseDto>>> GetAll(CategoryFilterParams filterParams)
        {
            var query = _context.TbCategories
                .Include(c => c.Parent)
                .Include(c => c.Children)
                .AsQueryable();

            // 🆕 فلترة: الرئيسية فقط
            if (filterParams.ParentOnly == true)
                query = query.Where(c => c.ParentId == null);

            // 🆕 فلترة: الفرعية فقط
            if (filterParams.ChildrenOnly == true)
                query = query.Where(c => c.ParentId != null);

            // 🆕 فلترة: أبناء صنف معين
            if (filterParams.ParentId.HasValue)
                query = query.Where(c => c.ParentId == filterParams.ParentId.Value);

            // فلترة: نشط/غير نشط
            if (filterParams.IsActive.HasValue)
                query = query.Where(c => c.IsActive == filterParams.IsActive.Value);

            // فلترة: البحث
            if (!string.IsNullOrWhiteSpace(filterParams.SearchTerm))
            {
                var searchTerm = filterParams.SearchTerm.ToLower();
                query = query.Where(c =>
                    c.NameAr.ToLower().Contains(searchTerm) ||
                    c.NameEn.ToLower().Contains(searchTerm));
            }

            var totalCount = await query.CountAsync();

            var categories = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((filterParams.PageNumber - 1) * filterParams.PageSize)
                .Take(filterParams.PageSize)
                .Select(c => new CategoryResponseDto
                {
                    Id = c.Id,
                    NameAr = c.NameAr,
                    NameEn = c.NameEn,
                    Image = c.Image,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    ParentId = c.ParentId,
                    ParentNameAr = c.Parent != null ? c.Parent.NameAr : null,
                    ParentNameEn = c.Parent != null ? c.Parent.NameEn : null,
                    ProductCount = c.Products != null ? c.Products.Count : 0,
                    Children = c.Children != null ? c.Children.Select(child => new CategoryResponseDto
                    {
                        Id = child.Id,
                        NameAr = child.NameAr,
                        NameEn = child.NameEn,
                        Image = child.Image,
                        IsActive = child.IsActive,
                        ParentId = child.ParentId,
                        ProductCount = child.Products != null ? child.Products.Count : 0
                    }).ToList() : null
                })
                .ToListAsync();

            return PagedResponse<List<CategoryResponseDto>>.SuccessResponse(
                categories,
                filterParams.PageNumber,
                filterParams.PageSize,
                totalCount,
                "تم جلب الفئات بنجاح"
            );
        }

        // ✅ جلب الأصناف الرئيسية مع أبنائها (للـ Dropdown أو Catalog)
        public async Task<ApiResponse<List<CategoryResponseDto>>> GetHierarchy()
        {
            var categories = await _context.TbCategories
                .Where(c => c.ParentId == null && c.IsActive)
                .Include(c => c.Children.Where(child => child.IsActive))
                .OrderBy(c => c.NameAr)
                .Select(c => new CategoryResponseDto
                {
                    Id = c.Id,
                    NameAr = c.NameAr,
                    NameEn = c.NameEn,
                    Image = c.Image,
                    IsActive = c.IsActive,
                    ProductCount = c.Products != null ? c.Products.Count : 0,
                    Children = c.Children.Select(child => new CategoryResponseDto
                    {
                        Id = child.Id,
                        NameAr = child.NameAr,
                        NameEn = child.NameEn,
                        Image = child.Image,
                        IsActive = child.IsActive,
                        ParentId = child.ParentId,
                        ProductCount = child.Products != null ? child.Products.Count : 0
                    }).ToList()
                })
                .ToListAsync();

            return ApiResponse<List<CategoryResponseDto>>.SuccessResponse(categories, "تم جلب التصنيفات بنجاح");
        }

        // ✅ جلب صنف بالـ ID
        public async Task<ApiResponse<CategoryResponseDto>> GetById(int id)
        {
            var category = await _context.TbCategories
                .Include(c => c.Parent)
                .Include(c => c.Children)
                .Where(c => c.Id == id)
                .Select(c => new CategoryResponseDto
                {
                    Id = c.Id,
                    NameAr = c.NameAr,
                    NameEn = c.NameEn,
                    Image = c.Image,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    ParentId = c.ParentId,
                    ParentNameAr = c.Parent != null ? c.Parent.NameAr : null,
                    ParentNameEn = c.Parent != null ? c.Parent.NameEn : null,
                    ProductCount = c.Products != null ? c.Products.Count : 0,
                    Children = c.Children != null ? c.Children.Select(child => new CategoryResponseDto
                    {
                        Id = child.Id,
                        NameAr = child.NameAr,
                        NameEn = child.NameEn,
                        Image = child.Image,
                        IsActive = child.IsActive,
                        ParentId = child.ParentId
                    }).ToList() : null
                })
                .FirstOrDefaultAsync();

            if (category == null)
                return ApiResponse<CategoryResponseDto>.FailureResponse("الفئة غير موجودة");

            return ApiResponse<CategoryResponseDto>.SuccessResponse(category, "تم جلب الفئة بنجاح");
        }

        // ✅ إنشاء صنف
        public async Task<ApiResponse<CategoryResponseDto>> Create(CreateCategoryDto dto)
        {
            // التحقق من التكرار
            var exists = await _context.TbCategories
                .AnyAsync(c => c.NameAr == dto.NameAr || c.NameEn == dto.NameEn);

            if (exists)
                return ApiResponse<CategoryResponseDto>.FailureResponse("اسم الفئة موجود مسبقاً");

            // 🆕 التحقق من وجود الصنف الأب
            if (dto.ParentId.HasValue)
            {
                var parentExists = await _context.TbCategories.AnyAsync(c => c.Id == dto.ParentId.Value);
                if (!parentExists)
                    return ApiResponse<CategoryResponseDto>.FailureResponse("الصنف الرئيسي غير موجود");
            }

            var category = new Category
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                Image = dto.Image,
                ParentId = dto.ParentId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _context.TbCategories.AddAsync(category);
            await _context.SaveChangesAsync();

            // جلب اسم الأب
            string? parentNameAr = null, parentNameEn = null;
            if (dto.ParentId.HasValue)
            {
                var parent = await _context.TbCategories.FindAsync(dto.ParentId.Value);
                parentNameAr = parent?.NameAr;
                parentNameEn = parent?.NameEn;
            }

            var response = new CategoryResponseDto
            {
                Id = category.Id,
                NameAr = category.NameAr,
                NameEn = category.NameEn,
                Image = category.Image,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                ParentId = category.ParentId,
                ParentNameAr = parentNameAr,
                ParentNameEn = parentNameEn,
                ProductCount = 0
            };

            return ApiResponse<CategoryResponseDto>.SuccessResponse(response, "تم إنشاء الفئة بنجاح");
        }

        // ✅ تحديث صنف
        public async Task<ApiResponse<CategoryResponseDto>> Update(int id, UpdateCategoryDto dto)
        {
            var category = await _context.TbCategories
                .Include(c => c.Parent)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return ApiResponse<CategoryResponseDto>.FailureResponse("الفئة غير موجودة");

            // التحقق من التكرار
            if (!string.IsNullOrEmpty(dto.NameAr) || !string.IsNullOrEmpty(dto.NameEn))
            {
                var exists = await _context.TbCategories
                    .AnyAsync(c => c.Id != id &&
                        ((dto.NameAr != null && c.NameAr == dto.NameAr) ||
                         (dto.NameEn != null && c.NameEn == dto.NameEn)));

                if (exists)
                    return ApiResponse<CategoryResponseDto>.FailureResponse("اسم الفئة موجود مسبقاً");
            }

            // 🆕 التحقق من الـ ParentId
            if (dto.ParentId.HasValue)
            {
                // لا يمكن أن يكون الصنف أباً لنفسه
                if (dto.ParentId.Value == id)
                    return ApiResponse<CategoryResponseDto>.FailureResponse("لا يمكن أن يكون الصنف أباً لنفسه");

                // التحقق من وجود الأب
                var parentExists = await _context.TbCategories.AnyAsync(c => c.Id == dto.ParentId.Value);
                if (!parentExists)
                    return ApiResponse<CategoryResponseDto>.FailureResponse("الصنف الرئيسي غير موجود");

                // 🆕 منع التسلسل الدائري (الابن لا يكون أباً للأب)
                var isCircular = await IsCircularReference(id, dto.ParentId.Value);
                if (isCircular)
                    return ApiResponse<CategoryResponseDto>.FailureResponse("لا يمكن إنشاء تسلسل دائري");
            }

            // تحديث الحقول
            if (!string.IsNullOrEmpty(dto.NameAr))
                category.NameAr = dto.NameAr;

            if (!string.IsNullOrEmpty(dto.NameEn))
                category.NameEn = dto.NameEn;

            if (dto.Image != null)
                category.Image = dto.Image;

            if (dto.IsActive.HasValue)
                category.IsActive = dto.IsActive.Value;

            if (dto.ParentId.HasValue || dto.ParentId == null)
                category.ParentId = dto.ParentId;

            category.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // إعادة جلب البيانات
            await _context.Entry(category).Reference(c => c.Parent).LoadAsync();
            var productCount = await _context.TbProducts.CountAsync(p => p.CategoryId == id);

            var responseDto = new CategoryResponseDto
            {
                Id = category.Id,
                NameAr = category.NameAr,
                NameEn = category.NameEn,
                Image = category.Image,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                ParentId = category.ParentId,
                ParentNameAr = category.Parent?.NameAr,
                ParentNameEn = category.Parent?.NameEn,
                ProductCount = productCount
            };

            return ApiResponse<CategoryResponseDto>.SuccessResponse(responseDto, "تم تحديث الفئة بنجاح");
        }

        // ✅ حذف صنف
        public async Task<ApiResponse> Delete(int id)
        {
            var category = await _context.TbCategories
                .Include(c => c.Products)
                .Include(c => c.Children)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return ApiResponse.FailureResponse("الفئة غير موجودة");

            // 🆕 التحقق من وجود أصناف فرعية
            if (category.Children != null && category.Children.Any())
                return ApiResponse.FailureResponse("لا يمكن حذف الفئة لوجود أصناف فرعية مرتبطة بها");

            if (category.Products != null && category.Products.Any())
                return ApiResponse.FailureResponse("لا يمكن حذف الفئة لوجود منتجات مرتبطة بها");

            _context.TbCategories.Remove(category);
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم حذف الفئة بنجاح");
        }

        // 🆕 Helper: التحقق من التسلسل الدائري
        private async Task<bool> IsCircularReference(int categoryId, int newParentId)
        {
            var currentParentId = newParentId;
            var visited = new HashSet<int>();

            while (currentParentId != 0)
            {
                if (visited.Contains(currentParentId))
                    return true;

                if (currentParentId == categoryId)
                    return true;

                visited.Add(currentParentId);

                var parent = await _context.TbCategories.FindAsync(currentParentId);
                currentParentId = parent?.ParentId ?? 0;
            }

            return false;
        }
    }
}