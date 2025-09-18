using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Auth
{
    public class ResetPasswordDto
    {
        [Required(ErrorMessage = "TokenIsRequired")]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "NewPasswordIsRequired")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "ConfirmPasswordIsRequired")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
