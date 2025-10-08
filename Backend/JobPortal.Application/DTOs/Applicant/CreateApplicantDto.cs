using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Applicant
{
    public class CreateApplicantDto
    {
        [Required(ErrorMessage = "AppFirstNameIsRequired")]
        [StringLength(200, ErrorMessage = "AppFirstNameLengthInvalid")]
        public string FirstName { get; set; } = string.Empty;

        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "AppLastNameIsRequired")]
        [StringLength(200, ErrorMessage = "AppLastNameLengthInvalid")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "AppEmailIsRequired")]
        [StringLength(200, ErrorMessage = "AppEmailLengthInvalid")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "AppEmailFormatInvalid")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "AppPhoneIsRequired")]
        public string Phone { get; set; } = string.Empty;

        public string? AlternatePhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "AppTechStackIsRequired")]
        public string TechnologyStack { get; set; } = string.Empty; //Store this in comma separated

        [Required(ErrorMessage = "AppTotalExpIsRequired")]
        public decimal TotalExperience { get; set; } = 0.0m;
        public IFormFile Resume { get; set; }
        public IFormFile? CoverLetter { get; set; }
    }
}
