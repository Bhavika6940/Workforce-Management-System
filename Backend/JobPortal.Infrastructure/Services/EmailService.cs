using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.Interfaces.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace JobPortal.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly EmailSettings _emailSettings;

        public EmailService(ILogger<EmailService> logger, IOptions<EmailSettings> emailSettings)
        {
            _logger = logger;
            _emailSettings = emailSettings.Value;
        }

        public async Task<Result<string>> SendResetPasswordEmailAsync(string email, string token)
        {

            if (email == null)
            {
                _logger.LogWarning($"email or reset password link not found.");
                return Result<string>.Fail($"email or reset password link not found.");
            }

            //Fetch reset-password link from appsettings.json
            var resetPasswordLink = _emailSettings.ResetPasswordLink;
            var linkWithToken = $"{resetPasswordLink}/reset-password?token={token}";

            //SMTP Configuration 
            var smtpClient = new SmtpClient(_emailSettings.SmtpHost)
            {
                Port = _emailSettings.SmtpPort,
                Credentials = new NetworkCredential(_emailSettings.Username,_emailSettings.Password),
                EnableSsl = _emailSettings.EnableSsl,
            };

            if (smtpClient == null)
            {
                _logger.LogWarning($"SMTP details are missing.");
                return Result<string>.Fail($"SMTP details are missing.");
            }

            //Email Configuration 
            var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.From),
                Subject = "Reset Your Password",
                Body = $"Click the link to reset your password: {linkWithToken}",
                IsBodyHtml = false,
            };

            //Add user email 
            mailMessage.To.Add(email);

            if (mailMessage == null)
            {
                _logger.LogWarning($"Mail message details are missing.");
                return Result<string>.Fail($"Mail message details are missing.");
            }

            await smtpClient.SendMailAsync(mailMessage);
            return Result<string>.Success(email, "Email sent successfully.");
        }
    }
}
