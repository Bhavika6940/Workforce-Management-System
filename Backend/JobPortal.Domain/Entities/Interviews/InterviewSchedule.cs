using JobPortal.Domain.Entities.Applicants;
using JobPortal.Domain.Entities.Jobs;
using JobPortal.Domain.Entities.Users;

namespace JobPortal.Domain.Entities.Interview
{
    public class InterviewSchedule
    {
        public int Id { get; set; }
        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; }

        public int JobId { get; set; }
        public Job Job { get; set; } 
        
        public int InterviewerId { get; set; }
        public User Interview { get; set; }


        public DateTime? InterviewDate { get; set; }
        public string? InterviewDetails{ get; set; }
        public string? Feedback { get; set; }
        public int? Rating { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;

    }
}