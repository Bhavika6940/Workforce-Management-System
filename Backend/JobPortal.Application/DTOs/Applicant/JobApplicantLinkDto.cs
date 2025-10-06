using JobPortal.Application.DTOs.Job;

namespace JobPortal.Application.DTOs.Applicant
{
    public class JobApplicantLinkDto
    {
        public int ApplicantId { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
        public JobDto Job { get; set; }  
    }
}