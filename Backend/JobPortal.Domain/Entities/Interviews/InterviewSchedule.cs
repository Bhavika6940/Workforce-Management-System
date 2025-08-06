using JobPortal.Domain.Entities.ApplicantEvaluations;
using JobPortal.Domain.Entities.Applicants;
using JobPortal.Domain.Entities.Interviews;
using JobPortal.Domain.Entities.Jobs;

namespace JobPortal.Domain.Entities.Interview
{
    public class InterviewSchedule
    {
        public int Id { get; set; }
        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; }

        public int JobId { get; set; }
        public Job Job { get; set; }

        public int ApplicantEvaluationId { get; set; }
        public ApplicantEvaluation ApplicantEvaluations { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;


        public ICollection<InterviewRound> InterviewRounds { get; set; }
    }
}