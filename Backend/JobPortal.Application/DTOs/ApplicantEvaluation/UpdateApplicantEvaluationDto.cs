namespace JobPortal.Application.DTOs.ApplicantEvaluation
{
    public class UpdateApplicantEvaluationDto
    {
        public int Id { get; set; }
        public int StatusCodeId { get; set; }
        public string? RejectionReason { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
