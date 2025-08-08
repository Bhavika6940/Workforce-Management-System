using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "UsernameIsRequired")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "PasswordIsRequired")]
        public string Password { get; set; } = string.Empty;
        public string deviceInfo { get; set; } = string.Empty;
    }
}

