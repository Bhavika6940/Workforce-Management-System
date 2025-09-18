namespace JobPortal.Domain.Entities.Tokens
{
    public class PasswordResetToken
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime Expiry { get; set; } = DateTime.Now;
        public bool IsUsed { get; set; } = false;
    }
}