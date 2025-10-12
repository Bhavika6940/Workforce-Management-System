namespace JobPortal.Application.DTOs.Applicant
{
    public class ApplicantDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string AlternatePhone { get; set; } = string.Empty;
        public string TechnologyStack { get; set; } = string.Empty; //Store this in comma separated
        public string totalExperience { get; set; } = string.Empty;
        public bool isActive { get; set; } = false;
    }
}
