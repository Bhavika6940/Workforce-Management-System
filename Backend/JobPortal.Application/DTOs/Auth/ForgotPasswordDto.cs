using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Auth
{
    public class ForgotPasswordDto
    {
        [Required(ErrorMessage = "UsernameIsRequired")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "EmailIsRequired")]
        public string Email { get; set; } = string.Empty;
    }
}
