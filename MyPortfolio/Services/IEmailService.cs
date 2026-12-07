namespace MyPortfolio.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string fromName, string fromEmail, string subject, string messageBody);
    }
}
