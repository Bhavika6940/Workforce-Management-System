using JobPortal.Application.DTOs.Job;

namespace JobPortal.Application.DTOs.ApplicantEvaluation
{
    public class EvaluatedApplicantDto
    {
        public int ApplicantId { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
        public JobDto Job { get; set; }
}
}
