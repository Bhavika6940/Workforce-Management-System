using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.ApplicantEvaluation
{
    public class AssignHiringManagerDto
    {
        [Required(ErrorMessage = "HiringMangerIdIsRequired")]
        public int HiringManagerId { get; set; }

        [Required(ErrorMessage = "AppIdIsRequired")]
        public int ApplicantId { get; set; }

        [Required(ErrorMessage = "JobIdIsRequired")]
        public int JobId { get; set; }
    }
}