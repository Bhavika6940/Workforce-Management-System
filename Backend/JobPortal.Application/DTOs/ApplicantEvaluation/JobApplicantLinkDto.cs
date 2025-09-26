namespace JobPortal.Application.DTOs.ApplicantEvaluation
{
    public class JobApplicantLinkDto
    {
        public int ApplicantId { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
        public int JobId { get; set; }
        public string JobCode { get; set; } = string.Empty;
    }
}