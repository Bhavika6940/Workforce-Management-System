using JobPortal.Domain.Entities.ApplicantEvaluations;
using JobPortal.Domain.Entities.Interview;

namespace JobPortal.Domain.Entities.Applicants
{
    public class Applicant
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? AlternatePhone { get; set; } = string.Empty;
        public string TechnologyStack { get; set; } = string.Empty;
        public decimal TotalExperience { get; set; } = 0.0m;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        public ICollection<ApplicantResumeMapping> ApplicantResumeMappings { get; set; }
        public ICollection<ApplicantCoverLetterMapping> ApplicantCoverLetterMappings { get; set; }
        public ICollection<ApplicantJobMapping> ApplicantJobMappings { get; set; }
        public ICollection<ApplicantEvaluation> ApplicantEvaluations { get; set; }
        public ICollection<InterviewSchedule> InterviewSchedules { get; set; }

    }
}
