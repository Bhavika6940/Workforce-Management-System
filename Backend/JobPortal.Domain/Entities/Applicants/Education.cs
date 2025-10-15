using JobPortal.Domain.Entities.MasterCodes;

namespace JobPortal.Domain.Entities.Applicants
{
    public class Education
    {
        public int Id { get; set; }
        public int ApplicantId { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public string SchoolOrInstituteName { get; set; } = string.Empty;
        public string BoardOrUniversity {  get; set; } = string.Empty;
        public double Percentage { get; set; } = 00.00d;
        public double CGPA { get; set; } = 0.0d;
        public string? Grade { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } = DateTime.Now.Date;
        public DateTime EndDate { get; set; } = DateTime.Now.Date;

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        public ICollection<ApplicantEducationMapping> ApplicantEducationMappings { get; set; }
    }
}