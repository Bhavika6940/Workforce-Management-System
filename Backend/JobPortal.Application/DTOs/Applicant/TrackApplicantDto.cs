using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Applicant
{
    public class TrackApplicantDto
    {
        public int ApplicantId { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
        public string JobCode { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}