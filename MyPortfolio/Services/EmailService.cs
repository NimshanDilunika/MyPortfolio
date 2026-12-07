using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace MyPortfolio.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string fromName, string fromEmail, string subject, string messageBody)
        {
            var smtpServer = _configuration["EmailSettings:SmtpServer"];
            var port = int.Parse(_configuration["EmailSettings:Port"] ?? "587");
            var senderEmail = _configuration["EmailSettings:SenderEmail"];
            var senderPassword = _configuration["EmailSettings:SenderPassword"];
            var receiverEmail = _configuration["EmailSettings:ReceiverEmail"];

            var email = new MimeMessage();
            // Display sender name with your authenticated address
            email.From.Add(new MailboxAddress($"Portfolio: {fromName}", senderEmail));
            email.To.Add(new MailboxAddress("Site Owner", receiverEmail));

            // Set Reply-To so clicking "Reply" responds directly to the visitor
            email.ReplyTo.Add(new MailboxAddress(fromName, fromEmail));

            email.Subject = $"[Portfolio Inquiry] {subject}";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                    <div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px;'>
                        <h2 style='color: #2563eb; margin-top: 0;'>New Contact Inquiry</h2>
                        <p><strong>Name:</strong> {fromName}</p>
                        <p><strong>Email:</strong> <a href='mailto:{fromEmail}'>{fromEmail}</a></p>
                        <p><strong>Subject:</strong> {subject}</p>
                        <hr style='border: none; border-top: 1px solid #cbd5e1; margin: 15px 0;' />
                        <h4 style='margin-bottom: 8px;'>Message:</h4>
                        <p style='white-space: pre-wrap; color: #334155; line-height: 1.6;'>{messageBody}</p>
                    </div>"
            };

            email.Body = bodyBuilder.ToMessageBody();

            using var smtp = new SmtpClient();
            try
            {
                // Connect via STARTTLS on port 587
                // Change this line:
                await smtp.ConnectAsync("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
                await smtp.AuthenticateAsync(senderEmail, senderPassword);
                await smtp.SendAsync(email);
            }
            finally
            {
                await smtp.DisconnectAsync(true);
            }
        }
    }
}