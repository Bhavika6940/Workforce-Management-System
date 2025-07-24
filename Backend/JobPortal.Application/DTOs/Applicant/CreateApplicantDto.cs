using Microsoft.AspNetCore.Http;

namespace JobPortal.Application.DTOs.Applicant
{
    public class CreateApplicantDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string TechnologyStack { get; set; } //Store this in comma separated
        public IFormFile ResumeFile { get; set; }
    }
}
