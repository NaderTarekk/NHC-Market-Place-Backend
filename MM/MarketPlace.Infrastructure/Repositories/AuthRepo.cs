using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.Entities;
using MarketPlace.Domain.Entities.DTOs;
using MarketPlace.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace MarketPlace.Infrastructure.Repositories
{
    public class AuthRepo : IAuth
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IJwtService _jwt;
        private readonly IEmailService _emailService;
        // private readonly IEmailService _emailService; // ⬅️ لو عندك Email Service

        public AuthRepo(
            IJwtService jwt,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _jwt = jwt;
            _emailService = emailService;
        }

        public async Task<ResponseMessage> Login(LoginDto request)
        {
            var result = await _signInManager.PasswordSignInAsync(request.Email, request.Password, false, false);
            if (!result.Succeeded)
                return new ResponseMessage { success = false, message = "خطأ في الإيميل او الباسورد" };

            var user = await _userManager.FindByEmailAsync(request.Email);

            // ✅ إنشاء Tokens
            var accessToken = _jwt.CreateToken(user);
            var refreshToken = _jwt.GenerateRefreshToken();

            // ✅ حفظ Refresh Token في Database
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            return new ResponseMessage
            {
                success = true,
                message = "تم تسجيل الدخول",
                token = accessToken,
                refreshToken = refreshToken,
                role = user.Role,
                user = user
            };
        }

        public async Task<object> RefreshTokenAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            var token = _jwt.CreateToken(user);
            return new { token = token, role = user.Role };
        }

        // ✅ تعديل Register لإضافة PhoneNumber
        public async Task<ResponseMessage> Register(RegisterDto request)
        {
            // التحقق من تطابق كلمة المرور
            if (request.Password != request.ConfirmPassword)
                return new ResponseMessage { success = false, message = "كلمة المرور غير متطابقة" };

            // التحقق من وجود البريد الإلكتروني
            var existEmail = await _userManager.FindByEmailAsync(request.Email);
            if (existEmail != null)
                return new ResponseMessage { success = false, message = "البريد الإلكتروني موجود بالفعل" };

            // التحقق من وجود رقم الهاتف (optional - لو موجود في RegisterDto)
            if (!string.IsNullOrEmpty(request.PhoneNumber))
            {
                var existPhone = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber);
                if (existPhone != null)
                    return new ResponseMessage { success = false, message = "رقم الهاتف مسجل بالفعل" };
            }

            // إنشاء المستخدم الجديد
            var user = new ApplicationUser
            {
                FullName = request.FullName, // استخدم FullName بدل FirstName, LastName...
                Email = request.Email,
                UserName = request.Email,
                PhoneNumber = request.PhoneNumber,
                Role = request.Role,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            // إنشاء الحساب
            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
                return new ResponseMessage
                {
                    success = false,
                    message = string.Join(", ", result.Errors.Select(e => e.Description))
                };

            // التأكد من وجود الـ Role
            if (!await _roleManager.RoleExistsAsync(request.Role))
            {
                await _roleManager.CreateAsync(new IdentityRole(request.Role));
            }

            // إضافة المستخدم للـ Role
            await _userManager.AddToRoleAsync(user, request.Role);

            // إرسال إيميل الترحيب
            await _emailService.SendWelcomeEmailAsync(user.Email, user.FullName);

            // إنشاء الـ Token
            var token = _jwt.CreateToken(user);

            return new ResponseMessage
            {
                success = true,
                message = "تم إنشاء الحساب بنجاح",
                token = token,
                role = user.Role,
                user = user
            };
        }

        // ✅ إرسال كود إعادة تعيين كلمة المرور مع Email
        public async Task<ApiResponseOnly> ForgotPassword(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                // لا نكشف إذا كان الإيميل موجود أم لا لأسباب أمنية
                return new ApiResponseOnly
                {
                    Success = false,
                    Message = "البريد الإلكتروني غير مسجل"
                };
            }

            // إنشاء كود من 6 أرقام
            var resetCode = new Random().Next(100000, 999999).ToString();

            // حفظ الكود في Database
            user.PasswordResetCode = resetCode;
            user.PasswordResetCodeExpiry = DateTime.UtcNow.AddMinutes(15);
            await _userManager.UpdateAsync(user);

            // ✅ إرسال الإيميل بالكود
            var emailSent = await _emailService.SendPasswordResetCodeAsync(
                user.Email,
                $"{user.FullName}",
                resetCode
            );

            if (!emailSent)
            {
                return new ApiResponseOnly
                {
                    Success = false,
                    Message = "حدث خطأ أثناء إرسال البريد الإلكتروني، يرجى المحاولة مرة أخرى"
                };
            }

            return new ApiResponseOnly
            {
                Success = true,
                Message = "تم إرسال كود إعادة تعيين كلمة المرور إلى بريدك الإلكتروني"
                // ⚠️ لا ترجع الكود في Production
            };
        }

        // ✅ جديد - التحقق من الكود
        public async Task<ResponseMessage> VerifyResetCode(string email, string code)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return new ResponseMessage { success = false, message = "البريد الإلكتروني غير موجود" };

            if (user.PasswordResetCode != code)
                return new ResponseMessage { success = false, message = "الكود غير صحيح" };

            if (user.PasswordResetCodeExpiry < DateTime.UtcNow)
                return new ResponseMessage { success = false, message = "انتهت صلاحية الكود" };

            // إنشاء Token للسماح بتغيير كلمة المرور
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            return new ResponseMessage
            {
                success = true,
                message = "الكود صحيح",
                token = token
            };
        }

        // ✅ جديد - إعادة تعيين كلمة المرور
        public async Task<ResponseMessage> ResetPassword(string email, string token, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return new ResponseMessage { success = false, message = "المستخدم غير موجود" };

            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (!result.Succeeded)
            {
                return new ResponseMessage
                {
                    success = false,
                    message = string.Join(", ", result.Errors.Select(e => e.Description))
                };
            }

            // مسح الكود بعد الاستخدام
            user.PasswordResetCode = null;
            user.PasswordResetCodeExpiry = null;
            await _userManager.UpdateAsync(user);

            // ✅ إرسال إشعار تغيير كلمة المرور
            await _emailService.SendPasswordChangedNotificationAsync(
                user.Email,
                $"{user.FullName}"
            );

            return new ResponseMessage
            {
                success = true,
                message = "تم تغيير كلمة المرور بنجاح"
            };
        }
    }
}