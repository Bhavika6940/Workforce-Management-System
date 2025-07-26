using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.User
{
    public class UpdateUserDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "FirstNameIsRequired")]
        [StringLength(200, ErrorMessage = "FirstNameLengthInvalid")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "LastNameIsRequired")]
        [StringLength(200, ErrorMessage = "LastNameLengthInvalid")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "PasswordIsRequired")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "EmailIsRequired")]
        [StringLength(200, ErrorMessage = "EmailLengthInvalid")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "EmailFormatInvalid")]
        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public List<int> RoleIds { get; set; } = new List<int>();
    }
}