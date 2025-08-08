using JobPortal.Domain.Entities.Users;

namespace JobPortal.Domain.Entities.RefreshToken
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public bool IsRevoked => RevokedAt.HasValue;
        public bool IsExpired => DateTime.Now >= ExpiresAt;
        public bool IsActive => !IsRevoked && !IsExpired;
        public int UserId { get; set; }
        public User User { get; set; } = default!;
        public string DeviceInfo { get; set; } = string.Empty;
    }
}
