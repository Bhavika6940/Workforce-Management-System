using System.ComponentModel.DataAnnotations;

namespace JobPortal.Domain.Entities.Applicant
{
    public class Applicant
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string TechnologyStack { get; set; } //Store this in comma separated
        public Resume Resume { get; set; } 

        //public ICollection<JobApplicant> JobApplications { get; set; };

    }
}
