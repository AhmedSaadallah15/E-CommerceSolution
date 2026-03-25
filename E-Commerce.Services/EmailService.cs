using E_Commerce.Services_Abstraction;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace E_Commerce.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendOtpEmailAsync(string email, string otp)
    {
        try
        {
            var smtpServer = _configuration["EmailSettings:SmtpServer"];
            var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]);
            var senderEmail = _configuration["EmailSettings:SenderEmail"];
            var senderPassword = _configuration["EmailSettings:SenderPassword"];
            var DisplayName = _configuration["DisplayName"];
            var message = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h2 style='color: #333;'>Password Reset OTP</h2>
                    <p>Hello,</p>
                    <p>You requested to reset your password. Use the following OTP code:</p>
                    <h1 style='color: #0066cc; font-size: 32px; letter-spacing: 5px;'>{otp}</h1>
                    <p><strong>This code will expire in 10 minutes.</strong></p>
                    <p>If you didn't request this, please ignore this email.</p>
                    <hr>
                    <p style='color: #666; font-size: 12px;'>E-Commerce App - Secure Password Reset</p>
                </body>
                </html>";

            using var client = new SmtpClient(smtpServer, smtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(senderEmail, senderPassword)
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail, DisplayName),
                Subject = "Password Reset OTP - E-Commerce App",
                Body = message,
                IsBodyHtml = true
            };

            mailMessage.To.Add(email);

            await client.SendMailAsync(mailMessage);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending email: {email} - {ex.Message}");
            throw; 
        }
    }
}