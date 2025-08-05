namespace JobPortal.Application.DTOs.InterviewSchedule
{
    public class AddRoundFeedbackDto
    {
        public int ApplicantId { get; set; }
        public int JobId { get; set; }
        public int InterviewRoundNumber { get; set; }
        public string Feedback { get; set; } = string.Empty;
        public int Rating { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
    }
}
