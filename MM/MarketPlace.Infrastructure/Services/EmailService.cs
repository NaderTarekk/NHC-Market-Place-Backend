using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.Entities;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace MarketPlace.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            try
            {
                using var client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort)
                {
                    Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password),
                    EnableSsl = _emailSettings.EnableSsl
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = isHtml
                };

                mailMessage.To.Add(toEmail);

                await client.SendMailAsync(mailMessage);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Email Error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendPasswordResetCodeAsync(string toEmail, string userName, string resetCode)
        {
            var subject = "🔐 كود إعادة تعيين كلمة المرور - المنصة التعليمية";
            var body = GetPasswordResetEmailTemplate(userName, resetCode);

            return await SendEmailAsync(toEmail, subject, body);
        }

        public async Task<bool> SendWelcomeEmailAsync(string toEmail, string userName)
        {
            var subject = "🎉 مرحباً بك في المنصة التعليمية";
            var body = GetWelcomeEmailTemplate(userName);

            return await SendEmailAsync(toEmail, subject, body);
        }

        public async Task<bool> SendPasswordChangedNotificationAsync(string toEmail, string userName)
        {
            var subject = "✅ تم تغيير كلمة المرور بنجاح";
            var body = GetPasswordChangedEmailTemplate(userName);

            return await SendEmailAsync(toEmail, subject, body);
        }

        #region Email Templates

        private string GetPasswordResetEmailTemplate(string userName, string resetCode)
        {
            return $@"
<!DOCTYPE html>
<html dir='rtl' lang='ar'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <meta http-equiv='X-UA-Compatible' content='IE=edge'>
    <title>إعادة تعيين كلمة المرور</title>
    <!--[if mso]>
    <noscript>
        <xml>
            <o:OfficeDocumentSettings>
                <o:PixelsPerInch>96</o:PixelsPerInch>
            </o:OfficeDocumentSettings>
        </xml>
    </noscript>
    <![endif]-->
    <style>
        @import url('https://fonts.googleapis.com/css2?family=Cairo:wght@400;600;700;800&display=swap');
        
        * {{
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }}
        
        body {{
            font-family: 'Cairo', Tahoma, Arial, sans-serif !important;
            direction: rtl;
            text-align: right;
        }}

h1{{color: #fff !important;}}
        
        @media only screen and (max-width: 620px) {{
            .email-container {{
                width: 100% !important;
                margin: 0 !important;
                border-radius: 0 !important;
            }}
            
            .email-content {{
                padding: 25px 20px !important;
            }}
            
            .header-section {{
                padding: 30px 20px !important;
            }}
            
            .otp-code {{
                font-size: 28px !important;
                letter-spacing: 8px !important;
                padding: 15px 25px !important;
            }}
            
            .otp-box {{
                padding: 20px 15px !important;
            }}
            
            .steps-list {{
                padding-right: 15px !important;
            }}
            
            .footer-section {{
                padding: 25px 20px !important;
            }}
        }}
    </style>
</head>
<body style='margin: 0; padding: 0; background-color: #0f172a; direction: rtl;'>
    
    <!-- Wrapper -->
    <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0' style='background: linear-gradient(180deg, #0f172a 0%, #1e1b4b 50%, #0f172a 100%); min-height: 100vh;'>
        <tr>
            <td align='center' style='padding: 40px 15px;'>
                
                <!-- Email Container -->
                <table role='presentation' class='email-container' width='580' cellspacing='0' cellpadding='0' border='0' style='background: linear-gradient(145deg, #1e293b 0%, #0f172a 100%); border-radius: 24px; box-shadow: 0 25px 80px rgba(99, 102, 241, 0.3), 0 0 0 1px rgba(99, 102, 241, 0.1); overflow: hidden;'>
                    
                    <!-- Decorative Top Border -->
                    <tr>
                        <td style='height: 4px; background: linear-gradient(90deg, #06b6d4, #8b5cf6, #ec4899, #8b5cf6, #06b6d4);'></td>
                    </tr>
                    
                    <!-- Header -->
                    <tr>
                        <td class='header-section' style='padding: 45px 40px 35px; text-align: center;'>
                            <!-- Logo Icon -->
                            <div style='width: 90px; height: 90px; background: linear-gradient(135deg, rgba(99, 102, 241, 0.2), rgba(139, 92, 246, 0.2)); border-radius: 50%; margin: 0 auto 25px; border: 2px solid rgba(139, 92, 246, 0.3); display: table;'>
                                <div style='display: table-cell; vertical-align: middle; text-align: center;'>
                                    <span style='font-size: 42px;'>🔐</span>
                                </div>
                            </div>
                            <p style='color: #94a3b8 !important; font-size: 20px; margin: 0;'>إعادة تعيين كلمة المرور</p>
                            <p style='color: #94a3b8 !important; font-size: 14px; margin: 0;'>طلب استعادة الحساب</p>
                        </td>
                    </tr>

                    <!-- Content -->
                    <tr>
                        <td class='email-content' style='padding: 10px 40px 40px;'>
                            
                            <!-- Greeting -->
                            <p style='color: #e2e8f0; font-size: 17px; margin: 0 0 20px; line-height: 1.9; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                مرحباً <strong style='color: #a78bfa;'>{userName}</strong> 👋
                            </p>
                            
                            <p style='color: #94a3b8; font-size: 15px; margin: 0 0 30px; line-height: 1.9; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                لقد تلقينا طلباً لإعادة تعيين كلمة المرور الخاصة بحسابك. استخدم الكود التالي لإتمام العملية:
                            </p>

                            <!-- OTP Code Box -->
                            <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0'>
                                <tr>
                                    <td class='otp-box' style='background: linear-gradient(135deg, rgba(99, 102, 241, 0.1) 0%, rgba(139, 92, 246, 0.1) 100%); border: 2px dashed rgba(139, 92, 246, 0.4); border-radius: 20px; padding: 35px 25px; text-align: center;'>
                                        <p style='color: #94a3b8; font-size: 13px; margin: 0 0 18px; font-family: Cairo, Tahoma, sans-serif;'>كود التحقق الخاص بك</p>
                                        
                                        <!-- OTP Code -->
                                        <div style='background: linear-gradient(135deg, #6366f1 0%, #8b5cf6 50%, #a855f7 100%); border-radius: 16px; padding: 22px 35px; display: inline-block; box-shadow: 0 10px 40px rgba(99, 102, 241, 0.4);'>
                                            <span class='otp-code' style='font-size: 38px; font-weight: 800; color: #ffffff; letter-spacing: 14px; font-family: monospace; text-shadow: 0 2px 10px rgba(0,0,0,0.2);'>{resetCode}</span>
                                        </div>
                                        
                                        <!-- Timer Warning -->
                                        <div style='margin-top: 22px; background: rgba(239, 68, 68, 0.1); border-radius: 10px; padding: 12px 20px; display: inline-block;'>
                                            <p style='color: #f87171; font-size: 13px; margin: 0; font-family: Cairo, Tahoma, sans-serif;'>
                                                <span style='margin-left: 5px;'>⏱️</span>
                                                هذا الكود صالح لمدة <strong>15 دقيقة</strong> فقط
                                            </p>
                                        </div>
                                    </td>
                                </tr>
                            </table>

                            <!-- Security Warning -->
                            <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0' style='margin-top: 30px;'>
                                <tr>
                                    <td style='background: linear-gradient(135deg, rgba(251, 191, 36, 0.1) 0%, rgba(245, 158, 11, 0.05) 100%); border-right: 4px solid #f59e0b; border-radius: 12px; padding: 18px 22px;'>
                                        <p style='color: #fbbf24; font-size: 14px; margin: 0; line-height: 1.8; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                            <strong>⚠️ تنبيه أمني:</strong>
                                            <br>
                                            <span style='color: #d4a574;'>إذا لم تطلب إعادة تعيين كلمة المرور، يرجى تجاهل هذا البريد الإلكتروني. حسابك آمن.</span>
                                        </p>
                                    </td>
                                </tr>
                            </table>

                            <!-- Steps Section -->
                            <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0' style='margin-top: 30px;'>
                                <tr>
                                    <td>
                                        <p style='color: #e2e8f0; font-size: 16px; font-weight: 700; margin: 0 0 18px; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                            <span style='margin-left: 8px;'>📝</span>
                                            خطوات إعادة التعيين:
                                        </p>
                                        <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0'>
                                            <tr>
                                                <td style='padding: 8px 0; color: #94a3b8; font-size: 14px; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                                    <span style='background: linear-gradient(135deg, #6366f1, #8b5cf6); color: #e2e8f0 !important; width: 24px; height: 24px; border-radius: 50%; display: inline-block; text-align: center; line-height: 24px; font-size: 12px; margin-left: 12px;'>1</span>
                                                    انسخ الكود الموضح أعلاه
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style='padding: 8px 0; color: #94a3b8; font-size: 14px; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                                    <span style='background: linear-gradient(135deg, #6366f1, #8b5cf6); color: #e2e8f0 !important; width: 24px; height: 24px; border-radius: 50%; display: inline-block; text-align: center; line-height: 24px; font-size: 12px; margin-left: 12px;'>2</span>
                                                    الصقه في صفحة إعادة تعيين كلمة المرور
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style='padding: 8px 0; color: #94a3b8; font-size: 14px; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                                    <span style='background: linear-gradient(135deg, #6366f1, #8b5cf6); color: #e2e8f0 !important; width: 24px; height: 24px; border-radius: 50%; display: inline-block; text-align: center; line-height: 24px; font-size: 12px; margin-left: 12px;'>3</span>
                                                    أدخل كلمة المرور الجديدة
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style='padding: 8px 0; color: #94a3b8; font-size: 14px; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                                    <span style='background: linear-gradient(135deg, #10b981, #06b6d4); color: #e2e8f0 !important; width: 24px; height: 24px; border-radius: 50%; display: inline-block; text-align: center; line-height: 24px; font-size: 12px; margin-left: 12px;'>✓</span>
                                                    استمتع بالوصول لحسابك!
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>

                        </td>
                    </tr>

                    <!-- Footer -->
                    <tr>
                        <td class='footer-section' style='background: rgba(15, 23, 42, 0.8); padding: 35px 40px; text-align: center; border-top: 1px solid rgba(99, 102, 241, 0.1);'>
                            <p style='color: #64748b; font-size: 14px; margin: 0 0 8px; font-family: Cairo, Tahoma, sans-serif;'>
                                تحتاج مساعدة؟ تواصل معنا
                            </p>
                            <p style='margin: 0 0 25px;'>
                                <a href='mailto:support@educational-platform.com' style='color: #a78bfa; font-size: 14px; text-decoration: none; font-family: Cairo, Tahoma, sans-serif;'>support@educational-platform.com</a>
                            </p>
                            
                            <!-- Social Icons -->
                            <div style='margin-bottom: 25px;'>
                                <a href='#' style='display: inline-block; margin: 0 8px; width: 40px; height: 40px; background: rgba(99, 102, 241, 0.1); border-radius: 50%; text-align: center; line-height: 40px; text-decoration: none;'>
                                    <span style='font-size: 18px;'>📘</span>
                                </a>
                                <a href='#' style='display: inline-block; margin: 0 8px; width: 40px; height: 40px; background: rgba(99, 102, 241, 0.1); border-radius: 50%; text-align: center; line-height: 40px; text-decoration: none;'>
                                    <span style='font-size: 18px;'>📸</span>
                                </a>
                                <a href='#' style='display: inline-block; margin: 0 8px; width: 40px; height: 40px; background: rgba(99, 102, 241, 0.1); border-radius: 50%; text-align: center; line-height: 40px; text-decoration: none;'>
                                    <span style='font-size: 18px;'>🐦</span>
                                </a>
                            </div>
                            
                            <div style='border-top: 1px solid rgba(99, 102, 241, 0.1); padding-top: 20px;'>
                                <p style='color: #475569; font-size: 12px; margin: 0; font-family: Cairo, Tahoma, sans-serif;'>
                                    © 2025 المنصة التعليمية. جميع الحقوق محفوظة
                                </p>
                            </div>
                        </td>
                    </tr>

                    <!-- Decorative Bottom Border -->
                    <tr>
                        <td style='height: 4px; background: linear-gradient(90deg, #06b6d4, #8b5cf6, #ec4899, #8b5cf6, #06b6d4);'></td>
                    </tr>

                </table>
                
            </td>
        </tr>
    </table>
    
</body>
</html>";
        }

        private string GetWelcomeEmailTemplate(string userName)
        {
            return $@"
<!DOCTYPE html>
<html dir='rtl' lang='ar'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <meta http-equiv='X-UA-Compatible' content='IE=edge'>
    <title>مرحباً بك في المنصة التعليمية</title>
    <style>
        @import url('https://fonts.googleapis.com/css2?family=Cairo:wght@400;600;700;800&display=swap');
        
        * {{
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }}
        
        body {{
            font-family: 'Cairo', Tahoma, Arial, sans-serif !important;
            direction: rtl;
            text-align: right;
        }}
        
        @media only screen and (max-width: 620px) {{
            .email-container {{
                width: 100% !important;
                border-radius: 0 !important;
            }}
            
            .email-content {{
                padding: 25px 20px !important;
            }}
            
            .header-section {{
                padding: 35px 20px !important;
            }}
            
            .feature-cell {{
                display: block !important;
                width: 100% !important;
                padding: 15px 0 !important;
            }}
            
            .cta-button {{
                padding: 14px 30px !important;
                font-size: 15px !important;
            }}
        }}
    </style>
</head>
<body style='margin: 0; padding: 0; background-color: #0f172a; direction: rtl;'>
    
    <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0' style='background: linear-gradient(180deg, #0f172a 0%, #064e3b 50%, #0f172a 100%); min-height: 100vh;'>
        <tr>
            <td align='center' style='padding: 40px 15px;'>
                
                <table role='presentation' class='email-container' width='580' cellspacing='0' cellpadding='0' border='0' style='background: linear-gradient(145deg, #1e293b 0%, #0f172a 100%); border-radius: 24px; box-shadow: 0 25px 80px rgba(16, 185, 129, 0.3), 0 0 0 1px rgba(16, 185, 129, 0.1); overflow: hidden;'>
                    
                    <!-- Decorative Top Border -->
                    <tr>
                        <td style='height: 4px; background: linear-gradient(90deg, #10b981, #06b6d4, #6366f1, #06b6d4, #10b981);'></td>
                    </tr>
                    
                    <!-- Header -->
                    <tr>
                        <td class='header-section' style='padding: 50px 40px 40px; text-align: center;'>
                            <!-- Celebration Icon -->
                            <div style='font-size: 70px; margin-bottom: 25px;'>🎓</div>
                            <h1 style='color: #94a3b8; margin: 0 0 12px; font-size: 28px; font-weight: 800; font-family: Cairo, Tahoma, sans-serif;'>مرحباً بك في المنصة التعليمية!</h1>
                            <p style='color: #94a3b8; font-size: 15px; margin: 0;'>رحلتك التعليمية تبدأ الآن</p>
                        </td>
                    </tr>

                    <!-- Content -->
                    <tr>
                        <td class='email-content' style='padding: 10px 40px 45px;'>
                            
                            <!-- Greeting -->
                            <div style='text-align: center; margin-bottom: 35px;'>
                                <p style='color: #e2e8f0; font-size: 20px; margin: 0 0 12px; font-family: Cairo, Tahoma, sans-serif;'>
                                    أهلاً وسهلاً <strong style='color: #34d399;'>{userName}</strong> 🎉
                                </p>
                                <p style='color: #94a3b8; font-size: 15px; margin: 0; line-height: 1.8; font-family: Cairo, Tahoma, sans-serif;'>
                                    نحن سعداء بانضمامك إلى عائلتنا التعليمية!<br>حسابك جاهز الآن للاستخدام.
                                </p>
                            </div>

                            <!-- Features Section -->
                            <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0' style='background: rgba(30, 41, 59, 0.5); border-radius: 20px; padding: 30px; border: 1px solid rgba(16, 185, 129, 0.1);'>
                                <tr>
                                    <td style='padding: 25px;'>
                                        <p style='color: #e2e8f0; font-size: 18px; font-weight: 700; margin: 0 0 25px; text-align: center; font-family: Cairo, Tahoma, sans-serif;'>
                                            <span style='margin-left: 8px;'>✨</span>
                                            ماذا يمكنك أن تفعل؟
                                        </p>
                                        
                                        <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0'>
                                            <tr>
                                                <td class='feature-cell' width='33%' style='text-align: center; padding: 15px;'>
                                                    <div style='width: 65px; height: 65px; background: linear-gradient(135deg, rgba(99, 102, 241, 0.2), rgba(139, 92, 246, 0.1)); border-radius: 50%; margin: 0 auto 15px; display: table;'>
                                                        <div style='display: table-cell; vertical-align: middle;'>
                                                            <span style='font-size: 28px;'>📚</span>
                                                        </div>
                                                    </div>
                                                    <p style='color: #e2e8f0; font-size: 14px; font-weight: 600; margin: 0 0 5px; font-family: Cairo, Tahoma, sans-serif;'>المواد الدراسية</p>
                                                    <p style='color: #64748b; font-size: 12px; margin: 0; font-family: Cairo, Tahoma, sans-serif;'>تصفح جميع المواد</p>
                                                </td>
                                                <td class='feature-cell' width='33%' style='text-align: center; padding: 15px;'>
                                                    <div style='width: 65px; height: 65px; background: linear-gradient(135deg, rgba(236, 72, 153, 0.2), rgba(244, 63, 94, 0.1)); border-radius: 50%; margin: 0 auto 15px; display: table;'>
                                                        <div style='display: table-cell; vertical-align: middle;'>
                                                            <span style='font-size: 28px;'>🎥</span>
                                                        </div>
                                                    </div>
                                                    <p style='color: #e2e8f0; font-size: 14px; font-weight: 600; margin: 0 0 5px; font-family: Cairo, Tahoma, sans-serif;'>الفيديوهات</p>
                                                    <p style='color: #64748b; font-size: 12px; margin: 0; font-family: Cairo, Tahoma, sans-serif;'>شاهد الشروحات</p>
                                                </td>
                                                <td class='feature-cell' width='33%' style='text-align: center; padding: 15px;'>
                                                    <div style='width: 65px; height: 65px; background: linear-gradient(135deg, rgba(16, 185, 129, 0.2), rgba(6, 182, 212, 0.1)); border-radius: 50%; margin: 0 auto 15px; display: table;'>
                                                        <div style='display: table-cell; vertical-align: middle;'>
                                                            <span style='font-size: 28px;'>📝</span>
                                                        </div>
                                                    </div>
                                                    <p style='color: #e2e8f0; font-size: 14px; font-weight: 600; margin: 0 0 5px; font-family: Cairo, Tahoma, sans-serif;'>الامتحانات</p>
                                                    <p style='color: #64748b; font-size: 12px; margin: 0; font-family: Cairo, Tahoma, sans-serif;'>اختبر معلوماتك</p>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>

                            <!-- CTA Button -->
                            <div style='text-align: center; margin-top: 35px;'>
                                <a href='https://nhc-educational-system-ui.runasp.net/' class='cta-button' style='background: linear-gradient(135deg, #10b981 0%, #06b6d4 100%); color: #ffffff; text-decoration: none; padding: 16px 45px; border-radius: 14px; font-size: 16px; font-weight: 700; display: inline-block; box-shadow: 0 10px 40px rgba(16, 185, 129, 0.4); font-family: Cairo, Tahoma, sans-serif;'>
                                    ابدأ التعلم الآن 🚀
                                </a>
                            </div>

                            <!-- Welcome Note -->
                            <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0' style='margin-top: 35px;'>
                                <tr>
                                    <td style='background: linear-gradient(135deg, rgba(16, 185, 129, 0.1) 0%, rgba(6, 182, 212, 0.05) 100%); border-right: 4px solid #10b981; border-radius: 12px; padding: 20px 22px;'>
                                        <p style='color: #34d399; font-size: 14px; margin: 0; line-height: 1.8; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                            <strong>💡 نصيحة:</strong>
                                            <span style='color: #94a3b8;'> ابدأ بتصفح المواد الدراسية واختر المادة التي تريد البدء بها. نتمنى لك رحلة تعليمية ممتعة!</span>
                                        </p>
                                    </td>
                                </tr>
                            </table>

                        </td>
                    </tr>

                    <!-- Footer -->
                    <tr>
                        <td class='footer-section' style='background: rgba(15, 23, 42, 0.8); padding: 35px 40px; text-align: center; border-top: 1px solid rgba(16, 185, 129, 0.1);'>
                            <p style='color: #64748b; font-size: 14px; margin: 0 0 20px; font-family: Cairo, Tahoma, sans-serif;'>
                                تابعنا على وسائل التواصل الاجتماعي
                            </p>
                            
                            <div style='margin-bottom: 25px;'>
                                <a href='#' style='display: inline-block; margin: 0 8px; width: 40px; height: 40px; background: rgba(16, 185, 129, 0.1); border-radius: 50%; text-align: center; line-height: 40px; text-decoration: none;'>
                                    <span style='font-size: 18px;'>📘</span>
                                </a>
                                <a href='#' style='display: inline-block; margin: 0 8px; width: 40px; height: 40px; background: rgba(16, 185, 129, 0.1); border-radius: 50%; text-align: center; line-height: 40px; text-decoration: none;'>
                                    <span style='font-size: 18px;'>📸</span>
                                </a>
                                <a href='#' style='display: inline-block; margin: 0 8px; width: 40px; height: 40px; background: rgba(16, 185, 129, 0.1); border-radius: 50%; text-align: center; line-height: 40px; text-decoration: none;'>
                                    <span style='font-size: 18px;'>🐦</span>
                                </a>
                            </div>
                            
                            <div style='border-top: 1px solid rgba(16, 185, 129, 0.1); padding-top: 20px;'>
                                <p style='color: #475569; font-size: 12px; margin: 0; font-family: Cairo, Tahoma, sans-serif;'>
                                    © 2025 المنصة التعليمية. جميع الحقوق محفوظة
                                </p>
                            </div>
                        </td>
                    </tr>

                    <!-- Decorative Bottom Border -->
                    <tr>
                        <td style='height: 4px; background: linear-gradient(90deg, #10b981, #06b6d4, #6366f1, #06b6d4, #10b981);'></td>
                    </tr>

                </table>
                
            </td>
        </tr>
    </table>
    
</body>
</html>";
        }

        private string GetPasswordChangedEmailTemplate(string userName)
        {
            return $@"
<!DOCTYPE html>
<html dir='rtl' lang='ar'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <meta http-equiv='X-UA-Compatible' content='IE=edge'>
    <title>تم تغيير كلمة المرور بنجاح</title>
    <style>
        @import url('https://fonts.googleapis.com/css2?family=Cairo:wght@400;600;700;800&display=swap');
        
        * {{
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }}
        
        body {{
            font-family: 'Cairo', Tahoma, Arial, sans-serif !important;
            direction: rtl;
            text-align: right;
        }}
        
        @media only screen and (max-width: 620px) {{
            .email-container {{
                width: 100% !important;
                border-radius: 0 !important;
            }}
            
            .email-content {{
                padding: 25px 20px !important;
            }}
            
            .header-section {{
                padding: 35px 20px !important;
            }}
        }}
    </style>
</head>
<body style='margin: 0; padding: 0; background-color: #0f172a; direction: rtl;'>
    
    <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0' style='background: linear-gradient(180deg, #0f172a 0%, #14532d 50%, #0f172a 100%); min-height: 100vh;'>
        <tr>
            <td align='center' style='padding: 40px 15px;'>
                
                <table role='presentation' class='email-container' width='580' cellspacing='0' cellpadding='0' border='0' style='background: linear-gradient(145deg, #1e293b 0%, #0f172a 100%); border-radius: 24px; box-shadow: 0 25px 80px rgba(16, 185, 129, 0.3), 0 0 0 1px rgba(16, 185, 129, 0.1); overflow: hidden;'>
                    
                    <!-- Decorative Top Border -->
                    <tr>
                        <td style='height: 4px; background: linear-gradient(90deg, #10b981, #059669, #10b981);'></td>
                    </tr>
                    
                    <!-- Header -->
                    <tr>
                        <td class='header-section' style='padding: 50px 40px 40px; text-align: center;'>
                            <!-- Success Icon -->
                            <div style='width: 100px; height: 100px; background: linear-gradient(135deg, rgba(16, 185, 129, 0.2), rgba(5, 150, 105, 0.2)); border-radius: 50%; margin: 0 auto 25px; border: 3px solid rgba(16, 185, 129, 0.3); display: table;'>
                                <div style='display: table-cell; vertical-align: middle; text-align: center;'>
                                    <span style='font-size: 50px;'>✅</span>
                                </div>
                            </div>
                            <h1 style='color: #94a3b8; margin: 0 0 10px; font-size: 26px; font-weight: 800; font-family: Cairo, Tahoma, sans-serif;'>تم تغيير كلمة المرور بنجاح</h1>
                            <p style='color: #94a3b8; font-size: 14px; margin: 0;'>حسابك محمي الآن</p>
                        </td>
                    </tr>

                    <!-- Content -->
                    <tr>
                        <td class='email-content' style='padding: 10px 40px 45px;'>
                            
                            <!-- Greeting -->
                            <p style='color: #e2e8f0; font-size: 17px; margin: 0 0 20px; line-height: 1.9; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                مرحباً <strong style='color: #34d399;'>{userName}</strong> 👋
                            </p>
                            
                            <p style='color: #94a3b8; font-size: 15px; margin: 0 0 30px; line-height: 1.9; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                نود إعلامك بأنه تم تغيير كلمة المرور الخاصة بحسابك بنجاح.
                            </p>

                            <!-- Success Box -->
                            <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0'>
                                <tr>
                                    <td style='background: linear-gradient(135deg, rgba(16, 185, 129, 0.15) 0%, rgba(5, 150, 105, 0.1) 100%); border: 1px solid rgba(16, 185, 129, 0.2); border-radius: 20px; padding: 35px 25px; text-align: center;'>
                                        <div style='font-size: 55px; margin-bottom: 15px;'>🔒</div>
                                        <p style='color: #34d399; font-size: 18px; margin: 0; font-weight: 700; font-family: Cairo, Tahoma, sans-serif;'>
                                            حسابك محمي بكلمة المرور الجديدة
                                        </p>
                                    </td>
                                </tr>
                            </table>

                            <!-- Security Warning -->
                            <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0' style='margin-top: 30px;'>
                                <tr>
                                    <td style='background: linear-gradient(135deg, rgba(251, 191, 36, 0.1) 0%, rgba(245, 158, 11, 0.05) 100%); border-right: 4px solid #f59e0b; border-radius: 12px; padding: 18px 22px;'>
                                        <p style='color: #fbbf24; font-size: 14px; margin: 0; line-height: 1.8; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                            <strong>⚠️ هام:</strong>
                                            <span style='color: #d4a574;'> إذا لم تقم بهذا التغيير، يرجى التواصل معنا فوراً لحماية حسابك.</span>
                                        </p>
                                    </td>
                                </tr>
                            </table>

                            <!-- Info Box -->
                            <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0' style='margin-top: 25px;'>
                                <tr>
                                    <td style='background: rgba(30, 41, 59, 0.5); border-radius: 14px; padding: 20px 25px; border: 1px solid rgba(16, 185, 129, 0.1);'>
                                        <table role='presentation' width='100%' cellspacing='0' cellpadding='0' border='0'>
                                            <tr>
                                                <td style='padding: 8px 0; color: #94a3b8; font-size: 14px; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                                    <span style='color: #64748b; margin-left: 10px;'>📅</span>
                                                    تاريخ التغيير: <strong style='color: #e2e8f0;'>{DateTime.Now:yyyy/MM/dd}</strong>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style='padding: 8px 0; color: #94a3b8; font-size: 14px; text-align: right; font-family: Cairo, Tahoma, sans-serif;'>
                                                    <span style='color: #64748b; margin-left: 10px;'>🕐</span>
                                                    الوقت: <strong style='color: #e2e8f0;'>{DateTime.Now:hh:mm tt}</strong>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>

                            <!-- CTA Button -->
                            <div style='text-align: center; margin-top: 35px;'>
                                <a href='https://nhc-educational-system-ui.runasp.net/auth/login' style='background: linear-gradient(135deg, #10b981 0%, #059669 100%); color: #ffffff; text-decoration: none; padding: 14px 40px; border-radius: 12px; font-size: 15px; font-weight: 700; display: inline-block; box-shadow: 0 10px 40px rgba(16, 185, 129, 0.3); font-family: Cairo, Tahoma, sans-serif;'>
                                    تسجيل الدخول الآن
                                </a>
                            </div>

                        </td>
                    </tr>

                    <!-- Footer -->
                    <tr>
                        <td class='footer-section' style='background: rgba(15, 23, 42, 0.8); padding: 35px 40px; text-align: center; border-top: 1px solid rgba(16, 185, 129, 0.1);'>
                            <p style='color: #64748b; font-size: 14px; margin: 0 0 8px; font-family: Cairo, Tahoma, sans-serif;'>
                                تحتاج مساعدة؟ تواصل معنا
                            </p>
                            <p style='margin: 0 0 25px;'>
                                <a href='mailto:support@educational-platform.com' style='color: #34d399; font-size: 14px; text-decoration: none; font-family: Cairo, Tahoma, sans-serif;'>support@educational-platform.com</a>
                            </p>
                            
                            <div style='border-top: 1px solid rgba(16, 185, 129, 0.1); padding-top: 20px;'>
                                <p style='color: #475569; font-size: 12px; margin: 0; font-family: Cairo, Tahoma, sans-serif;'>
                                    © 2025 المنصة التعليمية. جميع الحقوق محفوظة
                                </p>
                            </div>
                        </td>
                    </tr>

                    <!-- Decorative Bottom Border -->
                    <tr>
                        <td style='height: 4px; background: linear-gradient(90deg, #10b981, #059669, #10b981);'></td>
                    </tr>

                </table>
                
            </td>
        </tr>
    </table>
    
</body>
</html>";
        }

        #endregion
    }
}