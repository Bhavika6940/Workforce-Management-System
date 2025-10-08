namespace JobPortal.Application.DTOs.InterviewSchedule
{
    public class InterviewFilterDto
    {
        public int? InterviewerId { get; set; }
        public string? SearchTerm { get; set; }
        public string? SortBy { get; set; } = "id";
        public string? SortDirection { get; set; } = "asc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
