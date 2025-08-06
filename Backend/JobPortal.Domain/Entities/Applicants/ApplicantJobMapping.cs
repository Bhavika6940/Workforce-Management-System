using JobPortal.Domain.Entities.Jobs;
using JobPortal.Domain.Entities.MasterCodes;

namespace JobPortal.Domain.Entities.Applicants
{
    public class ApplicantJobMapping
    {
        public int Id { get; set; }

        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; }

        public int JobId { get; set; }
        public Job Job { get; set; }

        public int StatusCodeId { get; set; }
        public MasterCode MasterCode { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;

    }
}
