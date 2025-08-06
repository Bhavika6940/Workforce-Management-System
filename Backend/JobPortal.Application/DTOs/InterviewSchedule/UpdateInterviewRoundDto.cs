namespace JobPortal.Application.DTOs.InterviewSchedule
{
    public class UpdateInterviewRoundDto
    {
        public int Id { get; set; }
        public int InterviewerId { get; set; }
        public DateTime? InterviewDate { get; set; }
        public string? InterviewDetails { get; set; }
        public int StatusCodeId { get; set; }
    }
}
