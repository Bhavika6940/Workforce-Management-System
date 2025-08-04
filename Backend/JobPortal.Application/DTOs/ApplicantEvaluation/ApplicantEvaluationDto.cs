namespace JobPortal.Application.DTOs.ApplicantEvaluation
{
    public class ApplicantEvaluationDto
    {
        public int Id { get; set; }
        public string HiringManagerName { get; set; } = string.Empty;
        public string ApplicantName { get; set; } = string.Empty;
        public string JobCode { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? RejectionReason { get; set; } 
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
    }
}