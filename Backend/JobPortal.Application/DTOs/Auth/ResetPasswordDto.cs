using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Auth
{
    public class ResetPasswordDto
    {
        [Required(ErrorMessage = "UsernameIsRequired")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "NewPasswordIsRequired")]
        public string NewPassword { get; set; } = string.Empty;
    }
}
