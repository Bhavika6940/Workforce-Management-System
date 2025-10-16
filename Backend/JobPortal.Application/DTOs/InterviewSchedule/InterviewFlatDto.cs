namespace JobPortal.Application.DTOs.InterviewSchedule
{
    public class InterviewFlatDto
    {
        public int Id { get; set; }
        public int ApplicantId { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
        public string JobCode { get; set; } = string.Empty;

        //Interview Round Fields
        public int InterviewRoundId { get; set; }
        public int InterviewRoundNumber { get; set; }
        public int InterviewerId { get; set; }
        public string InterviewerName { get; set; } = string.Empty;
        public string? InterviewStartDateFormatted { get; set; } = string.Empty;
        public string? InterviewEndDateFormatted { get; set; } = string.Empty;
        public string? InterviewDetails { get; set; }
        public string? Feedback { get; set; }
        public int? Rating { get; set; }
        public int StatusCodeId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
