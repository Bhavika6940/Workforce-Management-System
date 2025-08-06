namespace JobPortal.Application.DTOs.InterviewSchedule
{
    public class RequestInterviewRoundDto
    {
        public int ApplicantId { get; set; }
        public int JobId { get; set; }
        public int RoundNumber { get; set; }
    }
}
