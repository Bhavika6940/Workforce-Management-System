namespace JobPortal.Application.DTOs.Applicant
{
    public class ApplicantListDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string AlternatePhone { get; set; } = string.Empty;
        public string TechnologyStack { get; set; } = string.Empty;
        public decimal TotalExperience{ get; set; } = 0.0m;
        public bool IsLinkedToJob { get; set; } = false;
        public bool IsActive { get; set; } = false;
    }
}
