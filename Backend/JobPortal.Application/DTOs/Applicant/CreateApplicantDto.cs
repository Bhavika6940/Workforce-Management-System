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
        
        [Required(ErrorMessage = "DOBIsRequired")]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage = "PANIsRequired")]
        public string Pan { get; set; } = string.Empty;


        [Required(ErrorMessage = "IdentificationIdIsRequired")]
        public int IdentificationId { get; set; }

        [Required(ErrorMessage = "IdentificationNumberIsRequired")]
        public string IdentificationNumber { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "AddressLineIsRequired")]
        [StringLength(500, ErrorMessage = "AddressLengthInvalid")]
        public string AddressLine1 { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "AddressLengthInvalid")]
        public string? AddressLine2 { get; set; } = string.Empty;

        [Required(ErrorMessage = "CityIsRequired")]
        public int CityId { get; set; }

        [StringLength(200, ErrorMessage = "OtherCityLengthInvalid")]
        public string? OtherCity { get; set; } = string.Empty;

        [Required(ErrorMessage = "PINCodeIsRequired")]
        public string PinCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "StateIsRequired")]
        public int StateId { get; set; }

        [StringLength(200, ErrorMessage = "OtherStateLengthInvalid")]
        public string? OtherState { get; set; } = string.Empty;

        [Required(ErrorMessage = "CountryIsRequired")]
        public int CountryId { get; set; }

        [StringLength(200, ErrorMessage = "OtherCountryLengthInvalid")]
        public string? OtherCountry { get; set; } = string.Empty;

        [Required(ErrorMessage = "AppTechStackIsRequired")]
        public string TechnologyStack { get; set; } = string.Empty; //Store this in comma separated

        [Required(ErrorMessage = "AppTotalExpIsRequired")]
        public decimal TotalExperience { get; set; } = 0.0m;
        
        public IFormFile Resume { get; set; }

        public IFormFile? CoverLetter { get; set; }
    }
}
