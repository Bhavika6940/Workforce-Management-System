using JobPortal.Application.Interfaces.Auth;
using Microsoft.Extensions.Options;

namespace JobPortal.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        public async Task SendResetPasswordEmailAsync(string email, string resetLink)
        {
            // Use SMTP or SendGrid here
            Console.WriteLine($"Sending reset link to {email}: {resetLink}");
            await Task.CompletedTask;
        }
    }
}
