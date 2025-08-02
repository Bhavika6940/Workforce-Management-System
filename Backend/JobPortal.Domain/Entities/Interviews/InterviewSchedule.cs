using JobPortal.Domain.Entities.Applicants;
using JobPortal.Domain.Entities.Jobs;
using JobPortal.Domain.Entities.Shared;
using JobPortal.Domain.Entities.Users;

namespace JobPortal.Domain.Entities.Interview
{
    public class InterviewSchedule
    {
        public int Id { get; set; }

        public int HiringManagerId { get; set; }
        public User HiringManager { get; set; }

        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; }

        public int JobCodeId { get; set; }
        public Job Job { get; set; }

        public int StatusCodeId { get; set; }
        public MasterCode MasterCode { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;

        public ICollection<InterviewRound> InterviewRounds { get; set; }
    }
}