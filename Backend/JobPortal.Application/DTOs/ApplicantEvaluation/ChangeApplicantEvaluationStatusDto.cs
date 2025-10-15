using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.ApplicantEvaluation
{
    public class ChangeApplicantEvaluationStatusDto
    {
        [Required(ErrorMessage = "IdIsRequired")]
        public int Id { get; set; }

        [Required(ErrorMessage = "StatusCodeIdIsRequired")]
        public int StatusCodeId { get; set; }
        public string? RejectionReason { get; set; }
    }
}
