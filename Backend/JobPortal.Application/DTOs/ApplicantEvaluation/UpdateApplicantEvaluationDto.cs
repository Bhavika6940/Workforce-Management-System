using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.ApplicantEvaluation
{
    public class UpdateApplicantEvaluationDto
    {
        [Required(ErrorMessage = "IdIsRequired")]
        public int Id { get; set; }

        [Required(ErrorMessage = "HiringMangerIdIsRequired")]
        public int HiringManagerId { get; set; }

        [Required(ErrorMessage = "StatusCodeIdIsRequired")]
        public int StatusCodeId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
