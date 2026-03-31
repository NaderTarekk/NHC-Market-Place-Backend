using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GovernoratesController : ControllerBase
    {
        private readonly IGovernorate _governorate;

        public GovernoratesController(IGovernorate governorate)
        {
            _governorate = governorate;
        }

        // Public - Get all active governorates (for checkout dropdown)
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = true)
        {
            var result = await _governorate.GetAll(activeOnly);
            return Ok(result);
        }

        // Public - Get shipping cost for governorate
        [HttpGet("{id}/shipping-cost")]
        public async Task<IActionResult> GetShippingCost(int id)
        {
            var result = await _governorate.GetShippingCost(id);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        // Admin - Get by ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _governorate.GetById(id);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        // Admin - Create
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateGovernorateDto dto)
        {
            var result = await _governorate.Create(dto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        // Admin - Update
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateGovernorateDto dto)
        {
            var result = await _governorate.Update(id, dto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        // Admin - Delete
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _governorate.Delete(id);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        // Admin - Seed Egyptian Governorates
        [HttpPost("seed")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SeedGovernorates()
        {
            // This will add all Egyptian governorates with default shipping costs
            var governorates = GetEgyptianGovernorates();

            foreach (var gov in governorates)
            {
                await _governorate.Create(gov);
            }

            return Ok(new { success = true, message = "تم إضافة المحافظات بنجاح", count = governorates.Count });
        }

        private static List<CreateGovernorateDto> GetEgyptianGovernorates()
        {
            return new List<CreateGovernorateDto>
            {
                // القاهرة الكبرى - شحن مجاني أو رخيص
                new() { NameAr = "القاهرة", NameEn = "Cairo", ShippingCost = 25, IsFreeShipping = false, SortOrder = 1 },
                new() { NameAr = "الجيزة", NameEn = "Giza", ShippingCost = 25, IsFreeShipping = false, SortOrder = 2 },
                new() { NameAr = "القليوبية", NameEn = "Qalyubia", ShippingCost = 30, IsFreeShipping = false, SortOrder = 3 },
                
                // الدلتا
                new() { NameAr = "الإسكندرية", NameEn = "Alexandria", ShippingCost = 35, IsFreeShipping = false, SortOrder = 4 },
                new() { NameAr = "البحيرة", NameEn = "Beheira", ShippingCost = 40, IsFreeShipping = false, SortOrder = 5 },
                new() { NameAr = "الغربية", NameEn = "Gharbia", ShippingCost = 35, IsFreeShipping = false, SortOrder = 6 },
                new() { NameAr = "كفر الشيخ", NameEn = "Kafr El Sheikh", ShippingCost = 40, IsFreeShipping = false, SortOrder = 7 },
                new() { NameAr = "الدقهلية", NameEn = "Dakahlia", ShippingCost = 35, IsFreeShipping = false, SortOrder = 8 },
                new() { NameAr = "دمياط", NameEn = "Damietta", ShippingCost = 40, IsFreeShipping = false, SortOrder = 9 },
                new() { NameAr = "الشرقية", NameEn = "Sharqia", ShippingCost = 35, IsFreeShipping = false, SortOrder = 10 },
                new() { NameAr = "المنوفية", NameEn = "Monufia", ShippingCost = 35, IsFreeShipping = false, SortOrder = 11 },
                
                // القناة
                new() { NameAr = "بورسعيد", NameEn = "Port Said", ShippingCost = 45, IsFreeShipping = false, SortOrder = 12 },
                new() { NameAr = "الإسماعيلية", NameEn = "Ismailia", ShippingCost = 40, IsFreeShipping = false, SortOrder = 13 },
                new() { NameAr = "السويس", NameEn = "Suez", ShippingCost = 45, IsFreeShipping = false, SortOrder = 14 },
                
                // الصعيد
                new() { NameAr = "الفيوم", NameEn = "Fayoum", ShippingCost = 40, IsFreeShipping = false, SortOrder = 15 },
                new() { NameAr = "بني سويف", NameEn = "Beni Suef", ShippingCost = 45, IsFreeShipping = false, SortOrder = 16 },
                new() { NameAr = "المنيا", NameEn = "Minya", ShippingCost = 50, IsFreeShipping = false, SortOrder = 17 },
                new() { NameAr = "أسيوط", NameEn = "Asyut", ShippingCost = 55, IsFreeShipping = false, SortOrder = 18 },
                new() { NameAr = "سوهاج", NameEn = "Sohag", ShippingCost = 55, IsFreeShipping = false, SortOrder = 19 },
                new() { NameAr = "قنا", NameEn = "Qena", ShippingCost = 60, IsFreeShipping = false, SortOrder = 20 },
                new() { NameAr = "الأقصر", NameEn = "Luxor", ShippingCost = 60, IsFreeShipping = false, SortOrder = 21 },
                new() { NameAr = "أسوان", NameEn = "Aswan", ShippingCost = 65, IsFreeShipping = false, SortOrder = 22 },
                
                // البحر الأحمر وسيناء
                new() { NameAr = "البحر الأحمر", NameEn = "Red Sea", ShippingCost = 70, IsFreeShipping = false, SortOrder = 23 },
                new() { NameAr = "شمال سيناء", NameEn = "North Sinai", ShippingCost = 60, IsFreeShipping = false, SortOrder = 24 },
                new() { NameAr = "جنوب سيناء", NameEn = "South Sinai", ShippingCost = 70, IsFreeShipping = false, SortOrder = 25 },
                
                // الحدود
                new() { NameAr = "مطروح", NameEn = "Matrouh", ShippingCost = 60, IsFreeShipping = false, SortOrder = 26 },
                new() { NameAr = "الوادي الجديد", NameEn = "New Valley", ShippingCost = 75, IsFreeShipping = false, SortOrder = 27 }
            };
        }
    }
}