namespace MarketPlace.Application.Interfaces
{

    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true);
        Task<bool> SendPasswordResetCodeAsync(string toEmail, string userName, string resetCode);
        Task<bool> SendWelcomeEmailAsync(string toEmail, string userName);
        Task<bool> SendPasswordChangedNotificationAsync(string toEmail, string userName);
    }
}
