using JobPortal.Domain.Entities.Interview;
using JobPortal.Domain.Entities.MasterCodes;
using JobPortal.Domain.Entities.Users;

namespace JobPortal.Domain.Entities.Interviews
{
    public class InterviewRound
    {
        public int Id { get; set; }
        public int InterviewScheduleId { get; set; }
        public InterviewSchedule InterviewSchedule { get; set; }

        public int InterviewerId { get; set; }
        public User Interviewer { get; set; }

        public int InterviewRoundNumber { get; set; }
        public DateTime? InterviewStart { get; set; }
        public DateTime? InterviewEnd { get; set; }
        public string? InterviewDetails { get; set; }
        public string? Feedback { get; set; }
        public int? Rating { get; set; }
        public int StatusCodeId { get; set; }
        public MasterCode StatusCode { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

    }
}
