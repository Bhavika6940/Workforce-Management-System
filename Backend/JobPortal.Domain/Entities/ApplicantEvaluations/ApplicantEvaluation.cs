using JobPortal.Domain.Entities.Applicants;
using JobPortal.Domain.Entities.Jobs;
using JobPortal.Domain.Entities.MasterCodes;
using JobPortal.Domain.Entities.Users;

namespace JobPortal.Domain.Entities.ApplicantEvaluations
{
    public class ApplicantEvaluation
    {
        public int Id { get; set; }

        public int HiringManagerId { get; set; }
        public User HiringManager { get; set; }
        
        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; }
        
        public int JobId { get; set; }
        public Job Job { get; set; }

        public int StatusCodeId { get; set; }
        public MasterCode StatusCode {  get; set; }
        public string? RejectionReason { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

    }
}
