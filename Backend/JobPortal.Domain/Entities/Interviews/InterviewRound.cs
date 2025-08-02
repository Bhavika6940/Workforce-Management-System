using JobPortal.Domain.Entities.Shared;
using JobPortal.Domain.Entities.Users;

namespace JobPortal.Domain.Entities.Interview
{
    public class InterviewRound
    {
        public int Id { get; set; }
        public int InterviewScheduleId { get; set; }
        public InterviewSchedule InterviewSchedule { get; set; }

        public int HiringManagerId { get; set; }
        public User HiringManager { get; set; }


        public int InterviewStatusCodeId { get; set; }
        public MasterCode InterviewStatus { get; set; }

        public DateTime? InterviewDate { get; set; }
        public string? InterviewDetails { get; set; }
        public string? Feedback {  get; set; }
        public int Rating { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;

    }
}
