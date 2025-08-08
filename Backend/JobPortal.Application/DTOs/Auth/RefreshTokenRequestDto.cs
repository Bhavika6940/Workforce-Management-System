using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Auth
{
    public class RefreshTokenRequestDto
    {
        [Required(ErrorMessage = "RefTokenIsRequired")]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
