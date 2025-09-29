namespace JobPortal.Application.DTOs.InterviewSchedule
{
    public class InterviewRoundDto
    {
        public int Id { get; set; }
        public string InterviewerName { get; set; } = string.Empty;
        public int InterviewRoundNumber { get; set; }
        public int InterviewerId { get; set; }
        public string? InterviewStartDateFormatted { get; set; } = string.Empty;
        public string? InterviewEndDateFormatted { get; set; } = string.Empty;
        public string? InterviewDetails { get; set; }
        public string? Feedback { get; set; }
        public int? Rating { get; set; }
        public int StatusCodeId { get; set; }
        public string Status { get; set; } = string.Empty;

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
    }
}
