using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;

namespace AuthScratch
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var smtpHost = "smtp.gmail.com";
            var smtpPort = 587;
            var senderEmail = "avneet01089@gmail.com";
            var password = "lgpajmkablqpkjeo"; // Stripped spaces

            Console.WriteLine($"Testing SMTP connection to {smtpHost}:{smtpPort} with {senderEmail}...");

            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("Test", senderEmail));
            email.To.Add(MailboxAddress.Parse(senderEmail));
            email.Subject = "SMTP Test";
            email.Body = new TextPart(TextFormat.Plain) { Text = "Test message" };

            using var smtp = new SmtpClient();
            try
            {
                await smtp.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);
                Console.WriteLine("Connected.");
                
                await smtp.AuthenticateAsync(senderEmail, password);
                Console.WriteLine("Authenticated.");
                
                await smtp.SendAsync(email);
                Console.WriteLine("Sent.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAILED:");
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                await smtp.DisconnectAsync(true);
            }
        }
    }
}
