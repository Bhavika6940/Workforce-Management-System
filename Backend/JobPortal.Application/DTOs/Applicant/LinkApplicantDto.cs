using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Applicant
{
    public class LinkApplicantDto
    {

        [Required(ErrorMessage = "AppIdIsRequired")]
        public int ApplicantId { get; set; }

        [Required(ErrorMessage = "JobIdIsRequired")]
        public int JobId { get; set; }

        [Required(ErrorMessage = "StatusCodeIdIsRequired")]
        public int StatusCodeId { get; set; }
    }
}
