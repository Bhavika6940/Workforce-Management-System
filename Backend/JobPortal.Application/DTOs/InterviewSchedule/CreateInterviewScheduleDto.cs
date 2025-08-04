using JobPortal.Domain.Constants;

namespace JobPortal.Application.DTOs.Interview
{
    public class CreateInterviewScheduleDto
    {
        public int ApplicantId { get; set; }
        public int JobId { get; set; }
        public int InterviewerId { get; set; }
        public DateTime InterviewDate { get; set; }
        public string? InterviewDetails { get; set; }
        public int StatusCodeId { get; set; } = InterviewRoundCodes.Pending;
    }
}
