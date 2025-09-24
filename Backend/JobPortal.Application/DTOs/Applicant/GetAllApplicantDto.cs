namespace JobPortal.Application.DTOs.Applicant
{
    public class GetAllApplicantDto
    {
        public int Id { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}