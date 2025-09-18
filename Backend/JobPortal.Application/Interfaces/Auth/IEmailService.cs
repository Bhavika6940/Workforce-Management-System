namespace JobPortal.Application.Interfaces.Auth
{
    public interface IEmailService
    {
        Task SendResetPasswordEmailAsync(string email, string resetLink);
    }
}
