using AuthService.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;

namespace AuthService.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpHost    = _configuration["EmailSettings:SmtpHost"]!;
            var smtpPort    = int.Parse(_configuration["EmailSettings:SmtpPort"]!);
            var senderEmail = _configuration["EmailSettings:SenderEmail"]?.Trim()!;
            var senderName  = _configuration["EmailSettings:SenderName"]?.Trim()!;
            
            // App Password: remove ALL whitespace
            var rawPassword = _configuration["EmailSettings:Password"] ?? "";
            var password    = new string(rawPassword.Where(c => !char.IsWhiteSpace(c)).ToArray());

            // LOGGING FOR USER DEBUGGING (Password is masked)
            Console.WriteLine($"[EmailService] Attempting send to: {toEmail}");
            Console.WriteLine($"[EmailService] Using Auth: {senderEmail}");
            Console.WriteLine($"[EmailService] Pwd Length: {password.Length} chars (Google App Pwds should be 16)");

            // 1. Prepare message
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(senderName, senderEmail));
            email.To.Add(MailboxAddress.Parse(toEmail.Trim()));
            email.Subject = subject;
            email.Body = new TextPart(TextFormat.Html) { Text = body };

            // 2. Send
            using var smtp = new SmtpClient();
            try
            {
                // Port 465 usually requires SslOnConnect
                // Port 587 usually requires StartTls
                var secureOptions = smtpPort == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls;
                
                await smtp.ConnectAsync(smtpHost, smtpPort, secureOptions);
                await smtp.AuthenticateAsync(senderEmail, password);
                await smtp.SendAsync(email);
            }
            finally
            {
                await smtp.DisconnectAsync(true);
            }
        }
    }
}
