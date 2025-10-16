using JobPortal.Domain.Entities.ApplicantEvaluations;
using JobPortal.Domain.Entities.Interview;
using JobPortal.Domain.Entities.MasterCodes;

namespace JobPortal.Domain.Entities.Applicants
{
    public class Applicant
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? AlternatePhone { get; set; } = string.Empty;
        public DateOnly DOB { get; set; }
        public string Pan { get; set; } = string.Empty;
        public int IdentificationId { get; set; }
        public string IdentificationNumber {  get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; } = string.Empty;
        public int CityId { get; set; }
        public string? OtherCity { get; set; } = string.Empty;
        public string PinCode { get; set; } = string.Empty;
        public int StateId { get; set; }
        public string? OtherState { get; set; } = string.Empty;
        public int CountryId { get; set; }
        public string? OtherCountry { get; set; } = string.Empty;
        public string TechnologyStack { get; set; } = string.Empty;
        public decimal TotalExperience { get; set; } = 0.0m;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        public MasterCode IdentificationCode { get; set; }
        public MasterCode CityCode { get; set; }
        public MasterCode StateCode { get; set; }
        public MasterCode CountryCode { get; set; }

        public ICollection<ApplicantEducationMapping> ApplicantEducationMappings { get; set; }
        public ICollection<ApplicantResumeMapping> ApplicantResumeMappings { get; set; }
        public ICollection<ApplicantCoverLetterMapping> ApplicantCoverLetterMappings { get; set; }
        public ICollection<ApplicantJobMapping> ApplicantJobMappings { get; set; }
        public ICollection<ApplicantEvaluation> ApplicantEvaluations { get; set; }
        public ICollection<InterviewSchedule> InterviewSchedules { get; set; }

    }
}