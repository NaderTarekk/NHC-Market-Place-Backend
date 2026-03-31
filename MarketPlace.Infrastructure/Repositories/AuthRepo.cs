using Google.Apis.Auth;
using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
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
            // ابحث بالإيميل أو الفون
            ApplicationUser? user = null;
            //await _roleManager.CreateAsync(new IdentityRole("ShippingEmployee"));
            //var role = await _roleManager.FindByNameAsync("DeliveryAgent");
            if (request.Email.Contains("@"))
                user = await _userManager.FindByEmailAsync(request.Email);
            else
                user = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == request.Email);
            
            if (user == null)
                return new ResponseMessage { success = false, message = "خطأ في بيانات الدخول" };

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
            if (!result.Succeeded)
                return new ResponseMessage { success = false, message = "خطأ في كلمة المرور" };

            var accessToken = _jwt.CreateToken(user);
            var refreshToken = _jwt.GenerateRefreshToken();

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
                FullName = request.FullName,
                Email = string.IsNullOrEmpty(request.Email) ? null : request.Email,
                // ✅ لو في إيميل استخدمه، لو لأ استخدم الفون أو Guid
                UserName = !string.IsNullOrEmpty(request.Email)
        ? request.Email
        : !string.IsNullOrEmpty(request.PhoneNumber)
            ? request.PhoneNumber
            : Guid.NewGuid().ToString(),
                PhoneNumber = request.PhoneNumber,
                Role = request.Role,
                EmailConfirmed = request.Role != "Vendor", // Vendors need approval
                CreatedAt = DateTime.UtcNow,
                IsApproved = request.Role != "Vendor", // فقط الـ Vendors يحتاجون موافقة
                BusinessName = request.BusinessName,
                CommercialRegistration = request.CommercialRegistration,
                TaxNumber = request.TaxNumber,
                BusinessAddress = request.BusinessAddress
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

            // if vendor role return different message without token
            if (request.Role == "Vendor")
            {
                return new ResponseMessage
                {
                    success = true,
                    message = "تم إرسال طلبك بنجاح! سيتم مراجعته من قبل الإدارة",
                    token = null, // No token for vendors until approved
                    role = null
                };
            }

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

        public async Task<ResponseMessage> GoogleLogin(string googleToken)
        {
            // التحقق من الـ token مع Google
            var payload = await VerifyGoogleToken(googleToken);
            if (payload == null)
                return new ResponseMessage { success = false, message = "Invalid Google token" };

            var user = await _userManager.FindByEmailAsync(payload.Email);

            if (user == null)
            {
                // مستخدم جديد
                return new ResponseMessage
                {
                    success = true,
                    isNewUser = true,
                    message = "New user - complete profile required"
                };
            }

            // مستخدم موجود
            var token = _jwt.CreateToken(user);
            return new ResponseMessage
            {
                success = true,
                isNewUser = false,
                token = token,
                role = user.Role,
                user = user
            };
        }

        public async Task<ResponseMessage> CompleteGoogleProfile(CompleteGoogleProfileDto request)
        {
            var payload = await VerifyGoogleToken(request.GoogleToken);
            if (payload == null)
                return new ResponseMessage { success = false, message = "Invalid token" };

            var user = new ApplicationUser
            {
                Email = payload.Email,
                UserName = payload.Email,
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow,
                Role = "User"
            };

            var result = await _userManager.CreateAsync(user);
            if (!result.Succeeded)
                return new ResponseMessage { success = false, message = "Failed to create user" };

            if (!await _roleManager.RoleExistsAsync("User"))
                await _roleManager.CreateAsync(new IdentityRole("User"));

            await _userManager.AddToRoleAsync(user, "User");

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

        private async Task<GoogleJsonWebSignature.Payload> VerifyGoogleToken(string token)
        {
            try
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { "YOUR_GOOGLE_CLIENT_ID.apps.googleusercontent.com" }
                };
                return await GoogleJsonWebSignature.ValidateAsync(token, settings);
            }
            catch
            {
                return null;
            }
        }

        public async Task<ResponseMessage> UpgradeToVendor(string userId, UpgradeToVendorDto request)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new ResponseMessage { success = false, message = "المستخدم غير موجود" };

            // ✅ احفظ بيانات الـ Vendor بس من غير تغيير الـ Role
            user.BusinessName = request.BusinessName;
            user.CommercialRegistration = request.CommercialRegistration;
            user.TaxNumber = request.TaxNumber;
            user.NationalId = request.NationalId;
            user.BusinessAddress = request.BusinessAddress;
            user.IsApproved = false; // ✅ في انتظار موافقة الأدمن
            user.UpdatedAt = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return new ResponseMessage
                {
                    success = false,
                    message = "فشل في تحديث البيانات"
                };

            return new ResponseMessage
            {
                success = true,
                message = "تم إرسال طلبك بنجاح! سيتم مراجعته من قبل الإدارة"
            };
        }

        public async Task<ApiResponseOnly> ApproveVendorUpgrade(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new ApiResponseOnly { Success = false, Message = "المستخدم غير موجود" };

            // ✅ تحقق إن عنده بيانات vendor
            if (string.IsNullOrEmpty(user.BusinessName))
                return new ApiResponseOnly { Success = false, Message = "لا يوجد طلب ترقية" };

            // ✅ غير الـ Role
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            if (!await _roleManager.RoleExistsAsync("Vendor"))
                await _roleManager.CreateAsync(new IdentityRole("Vendor"));

            await _userManager.AddToRoleAsync(user, "Vendor");

            // ✅ حدث البيانات
            user.Role = "Vendor";
            user.IsApproved = true;
            user.UpdatedAt = DateTime.UtcNow;

            await _userManager.UpdateAsync(user);

            return new ApiResponseOnly
            {
                Success = true,
                Message = "تم قبول طلب الترقية بنجاح"
            };
        }

        public async Task<ApiResponseOnly> RejectVendorUpgrade(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new ApiResponseOnly { Success = false, Message = "المستخدم غير موجود" };

            // ✅ امسح بيانات الـ Vendor
            user.BusinessName = null;
            user.CommercialRegistration = null;
            user.TaxNumber = null;
            user.BusinessAddress = null;
            user.IsApproved = false;
            user.UpdatedAt = DateTime.UtcNow;

            await _userManager.UpdateAsync(user);

            return new ApiResponseOnly
            {
                Success = true,
                Message = "تم رفض طلب الترقية"
            };
        }

        public async Task<object> GetPendingVendorRequests()
        {
            var users = await _userManager.Users
                .Where(u => u.Role == "Customer" &&
                            !string.IsNullOrEmpty(u.BusinessName) &&
                            u.IsApproved == false)
                .Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Email,
                    u.BusinessName,
                    u.CommercialRegistration,
                    u.TaxNumber,
                    u.BusinessAddress,
                    u.CreatedAt
                })
                .ToListAsync();

            return new { success = true, data = users };
        }
    }
}